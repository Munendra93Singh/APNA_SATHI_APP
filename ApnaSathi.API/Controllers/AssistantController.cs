using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using ApnaSathi.API.Models;
using ApnaSathi.Application.Assistant;
using ApnaSathi.Domain;
using ApnaSathi.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace ApnaSathi.API.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/assistant")]
public sealed class AssistantController : ControllerBase
{
    private const decimal MaximumAmount = 9999999999999999.99m;
    private readonly ApnaSathiDbContext _db;
    private readonly ILifeAssistantService _assistant;
    private readonly ILanguageModelProvider _languageModel;

    public AssistantController(
        ApnaSathiDbContext db,
        ILifeAssistantService assistant,
        ILanguageModelProvider languageModel)
    {
        _db = db;
        _assistant = assistant;
        _languageModel = languageModel;
    }

    public sealed record AssistantMessageRequest(string Prompt, string Language);
    public sealed record AssistantActionPayload(
        string Kind,
        decimal? Amount = null,
        string? Person = null,
        string? Category = null,
        DateTimeOffset? DueAt = null,
        string? ReminderTitle = null,
        Guid? LoanId = null,
        DateTimeOffset? OccurredAt = null);
    public sealed record AssistantActionPreview(
        Guid Id,
        string Kind,
        decimal? Amount,
        string? Person,
        string? Category,
        DateTimeOffset? DueAt,
        string? ReminderTitle,
        DateTimeOffset? Date);
    public sealed record AssistantMessageResponse(
        string Intent,
        string Response,
        bool IsMock,
        string? SuggestedRoute,
        bool RequiresConfirmation,
        Guid? ActionRequestId,
        AssistantActionPreview? ActionPreview = null);
    public sealed record ApproveActionRequest(bool Approved);
    public sealed record UpdateActionRequest(
        decimal? Amount,
        string? Person,
        string? Category,
        DateTimeOffset? DueAt,
        string? ReminderTitle,
        DateTimeOffset? OccurredAt);

    [HttpPost("messages")]
    [RequestSizeLimit(4096)]
    public async Task<ActionResult<ApiResponse<AssistantMessageResponse>>> Send(
        AssistantMessageRequest request, CancellationToken cancellationToken)
    {
        var prompt = request.Prompt?.Trim();
        var language = request.Language?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(prompt) || prompt.Length > 1000)
            return BadRequest(new ApiResponse<AssistantMessageResponse>(false, "Validation failed", null,
                new[] { "Prompt must contain between 1 and 1000 characters" }));
        if (language is not ("hi" or "en"))
            return BadRequest(new ApiResponse<AssistantMessageResponse>(false, "Validation failed", null,
                new[] { "Language must be hi or en" }));
        if (!TryGetUserId(out var userId)) return Unauthorized();

        var intent = await _languageModel.UnderstandAsync(prompt, language, DateTimeOffset.UtcNow, cancellationToken);
        var queryResponse = await AnswerQueryAsync(intent, userId, language, cancellationToken);
        if (queryResponse is not null) return Ok(Envelope(queryResponse));
        if (intent.Kind == AssistantIntentKind.CancelAction && intent.ActionRequestId.HasValue)
            return await CancelPendingActionAsync(intent.ActionRequestId.Value, userId, language, cancellationToken);

        if (IsActionIntent(intent.Kind))
            return await CreateActionDraftAsync(intent, userId, language, cancellationToken);

        var draft = _assistant.CreateDraft(prompt, language);
        return Ok(Envelope(new AssistantMessageResponse(draft.Intent, draft.Response, true,
            draft.SuggestedRoute, false, null)));
    }

    [HttpPut("actions/{id:guid}")]
    public async Task<ActionResult<ApiResponse<AssistantActionPreview>>> UpdatePendingAction(
        Guid id, UpdateActionRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var action = await _db.AIActionRequests.FirstOrDefaultAsync(
            x => x.Id == id && x.UserId == userId && x.IsActive && x.Status == "PendingApproval", cancellationToken);
        if (action is null) return NotFound();

        var payload = DeserializePayload(action.PayloadJson);
        if (payload is null) return Conflict(new ApiResponse<AssistantActionPreview>(false,
            "Action could not be edited", null, new[] { "The saved action draft is invalid" }));
        if (payload.Kind == nameof(AssistantIntentKind.RecordRepayment) && request.Person is not null)
        {
            var matches = await _db.Loans.Where(x => x.UserId == userId && x.IsActive
                    && x.PrincipalAmount > x.RepaidAmount
                    && x.Counterparty.ToLower() == request.Person.Trim().ToLower())
                .Select(x => x.Id).Take(2).ToListAsync(cancellationToken);
            if (matches.Count != 1)
                return BadRequest(new ApiResponse<AssistantActionPreview>(false, "Loan selection is ambiguous", null,
                    new[] { "Choose a person with exactly one outstanding loan before saving this edit" }));
            payload = payload with { LoanId = matches[0] };
        }
        var updated = payload with
        {
            Amount = request.Amount ?? payload.Amount,
            Person = request.Person is null ? payload.Person : request.Person.Trim(),
            Category = request.Category is null ? payload.Category : request.Category.Trim(),
            DueAt = request.DueAt ?? payload.DueAt,
            ReminderTitle = request.ReminderTitle is null ? payload.ReminderTitle : request.ReminderTitle.Trim(),
            OccurredAt = request.OccurredAt ?? payload.OccurredAt
        };
        var validation = ValidateAction(updated);
        if (validation is not null)
            return BadRequest(new ApiResponse<AssistantActionPreview>(false, "Validation failed", null, new[] { validation }));

        action.PayloadJson = JsonSerializer.Serialize(updated);
        action.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<AssistantActionPreview>(true, "Action draft updated",
            Preview(action.Id, updated), Array.Empty<string>()));
    }

    [HttpPost("actions/{id:guid}/approve")]
    public async Task<ActionResult<ApiResponse<object>>> ApproveAction(
        Guid id, ApproveActionRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var action = await _db.AIActionRequests.FirstOrDefaultAsync(
            x => x.Id == id && x.UserId == userId && x.IsActive, cancellationToken);
        if (action is null) return NotFound();
        if (action.Status != "PendingApproval")
            return Conflict(new ApiResponse<object>(false, "Action already processed", null,
                new[] { "This action can only be approved or cancelled once" }));

        var payload = DeserializePayload(action.PayloadJson);
        if (payload is null)
            return BadRequest(new ApiResponse<object>(false, "Invalid action", null,
                new[] { "The action draft could not be validated" }));
        if (!request.Approved)
        {
            action.Status = "Cancelled";
            action.UpdatedAt = DateTime.UtcNow;
            _db.AIActionApprovals.Add(new AIActionApproval
            {
                ActionRequestId = action.Id,
                UserId = userId,
                Decision = "Rejected",
                DecisionAt = DateTime.UtcNow
            });
            await _db.SaveChangesAsync(cancellationToken);
            return Ok(new ApiResponse<object>(true, "Action cancelled; nothing was saved", null, Array.Empty<string>()));
        }

        var validation = ValidateAction(payload);
        if (validation is not null)
            return BadRequest(new ApiResponse<object>(false, "Confirmation incomplete", null, new[] { validation }));

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var execution = await ExecuteApprovedActionAsync(action, payload, userId, cancellationToken);
            action.Status = "Executed";
            action.UpdatedAt = DateTime.UtcNow;
            _db.AIActionApprovals.Add(new AIActionApproval
            {
                ActionRequestId = action.Id,
                UserId = userId,
                Decision = "Approved",
                DecisionAt = DateTime.UtcNow
            });
            await _db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Ok(new ApiResponse<object>(true, execution, new { actionRequestId = action.Id },
                Array.Empty<string>()));
        }
        catch (DbUpdateException error) when (
            error.InnerException is SqlException sqlError && sqlError.Number is 2601 or 2627)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Conflict(new ApiResponse<object>(false, "Duplicate action prevented", null,
                new[] { "This approved action has already been processed" }));
        }
        catch (InvalidOperationException error)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Conflict(new ApiResponse<object>(false, "Action could not be completed", null,
                new[] { error.Message }));
        }
    }

    [HttpGet("capabilities")]
    [AllowAnonymous]
    public IActionResult Capabilities() =>
        Ok(new ApiResponse<object>(true, "Provider status retrieved",
            new
            {
                languageModel = new { provider = "RuleBasedMock", isMock = true, isConfigured = true },
                speechToText = new { provider = "BrowserSpeechRecognition", serverProviderConfigured = false },
                textToSpeech = new { provider = "BrowserSpeechSynthesis", serverProviderConfigured = false },
                audioStorageEnabled = false
            }, Array.Empty<string>()));

    private async Task<AssistantMessageResponse?> AnswerQueryAsync(
        AssistantIntent intent, Guid userId, string language, CancellationToken cancellationToken)
    {
        var hindi = language == "hi";
        if (intent.Kind == AssistantIntentKind.QueryMonthlyExpense)
        {
            var now = DateTime.UtcNow;
            var start = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var records = _db.Transactions.AsNoTracking().Where(x =>
                x.UserId == userId && x.IsActive && x.TransactionDate >= start && x.TransactionDate < start.AddMonths(1));
            var income = await records.Where(x => x.Type == "Income").SumAsync(x => (decimal?)x.Amount, cancellationToken) ?? 0;
            var expense = await records.Where(x => x.Type == "Expense").SumAsync(x => (decimal?)x.Amount, cancellationToken) ?? 0;
            var response = hindi
                ? $"इस महीने दर्ज आय ₹{income:N2}, खर्च ₹{expense:N2}, शेष ₹{income - expense:N2} है।"
                : $"This month, recorded income is ₹{income:N2}, expenses are ₹{expense:N2}, and balance is ₹{income - expense:N2}.";
            return new AssistantMessageResponse("finance_summary", response, true, "/household", false, null);
        }

        if (intent.Kind == AssistantIntentKind.QueryPendingLoans)
        {
            var loans = await _db.Loans.AsNoTracking()
                .Where(x => x.UserId == userId && x.IsActive && x.PrincipalAmount > x.RepaidAmount)
                .Select(x => new { x.Direction, x.Counterparty, Remaining = x.PrincipalAmount - x.RepaidAmount })
                .ToListAsync(cancellationToken);
            if (loans.Count == 0)
                return new AssistantMessageResponse("pending_loans",
                    hindi ? "आपका कोई बकाया उधार दर्ज नहीं है।" : "You have no recorded outstanding loans.",
                    true, "/household", false, null);
            var details = string.Join("; ", loans.Select(x => $"{x.Counterparty}: ₹{x.Remaining:N2} ({x.Direction})"));
            return new AssistantMessageResponse("pending_loans", details, true, "/household", false, null);
        }

        if (intent.Kind == AssistantIntentKind.QueryTodayTasks)
        {
            var start = DateTime.UtcNow.Date;
            var until = start.AddDays(1);
            var tasks = await _db.LifeTasks.AsNoTracking().Where(x =>
                    x.UserId == userId && x.IsActive && x.Status != "Completed" && x.DueAt < until)
                .OrderBy(x => x.DueAt).Select(x => x.Title).Take(20).ToListAsync(cancellationToken);
            var reminders = await _db.LifeReminders.AsNoTracking().Where(x =>
                    x.UserId == userId && x.IsActive && x.Status == "Pending" && x.RemindAt < until)
                .OrderBy(x => x.RemindAt).Select(x => x.Title).Take(20).ToListAsync(cancellationToken);
            var all = tasks.Concat(reminders).ToList();
            var summary = all.Count == 0
                ? (hindi ? "आज के लिए कोई काम या रिमाइंडर दर्ज नहीं है।" : "You have no tasks or reminders recorded for today.")
                : string.Join(", ", all);
            return new AssistantMessageResponse("today_tasks", summary, true, "/dashboard", false, null);
        }
        return null;
    }

    private async Task<ActionResult<ApiResponse<AssistantMessageResponse>>> CreateActionDraftAsync(
        AssistantIntent intent, Guid userId, string language, CancellationToken cancellationToken)
    {
        var payload = new AssistantActionPayload(
            intent.Kind.ToString(),
            intent.Amount,
            intent.Person,
            intent.Category,
            intent.DueAt,
            intent.ReminderTitle,
            OccurredAt: intent.OccurredAt);
        if (intent.Kind == AssistantIntentKind.RecordRepayment)
        {
            if (string.IsNullOrWhiteSpace(intent.Person))
                return Ok(Envelope(Clarification(intent.Kind, language, "Please specify the person's name.")));
            var matchingLoans = await _db.Loans.Where(x => x.UserId == userId && x.IsActive
                    && x.PrincipalAmount > x.RepaidAmount
                    && x.Counterparty.ToLower() == intent.Person.ToLower())
                .OrderBy(x => x.CreatedAt)
                .ToListAsync(cancellationToken);
            if (matchingLoans.Count == 0)
                return Ok(Envelope(Clarification(intent.Kind, language, "I couldn't find an outstanding loan for that person.")));
            if (matchingLoans.Count > 1)
                return Ok(Envelope(Clarification(intent.Kind, language,
                    "There are multiple outstanding loans for this person. Open My Ledger and select the loan to repay.")));
            payload = payload with { LoanId = matchingLoans[0].Id };
        }

        var validation = ValidateAction(payload);
        if (validation is not null)
            return Ok(Envelope(Clarification(intent.Kind, language, validation)));

        if (intent.Kind == AssistantIntentKind.RecordRepayment && payload.LoanId.HasValue)
        {
            var loan = await _db.Loans.AsNoTracking().FirstAsync(x => x.Id == payload.LoanId.Value, cancellationToken);
            if (payload.Amount > loan.PrincipalAmount - loan.RepaidAmount)
                return Ok(Envelope(Clarification(intent.Kind, language, "The repayment exceeds the remaining amount.")));
        }

        var action = new AIActionRequest
        {
            UserId = userId,
            Intent = payload.Kind,
            PayloadJson = JsonSerializer.Serialize(payload),
            Status = "PendingApproval"
        };
        _db.AIActionRequests.Add(action);
        await _db.SaveChangesAsync(cancellationToken);
        var preview = Preview(action.Id, payload);
        var response = language == "hi"
            ? "इस कार्रवाई को सेव करने से पहले विवरण जाँचें और पुष्टि करें। अभी कुछ भी सेव नहीं हुआ है।"
            : "Review the exact details and confirm before saving. Nothing has been saved yet.";
        return Ok(Envelope(new AssistantMessageResponse(payload.Kind, response, true,
            "/household", true, action.Id, preview)));
    }

    private async Task<string> ExecuteApprovedActionAsync(
        AIActionRequest action,
        AssistantActionPayload payload,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var amount = payload.Amount ?? 0m;
        switch (Enum.TryParse<AssistantIntentKind>(payload.Kind, out var kind) ? kind : AssistantIntentKind.Unknown)
        {
            case AssistantIntentKind.CreateIncome:
            case AssistantIntentKind.CreateExpense:
            {
                var type = kind == AssistantIntentKind.CreateIncome ? "Income" : "Expense";
                var categoryName = type == "Income" ? "Income" : payload.Category ?? "Other";
                var category = await _db.ExpenseCategories.FirstOrDefaultAsync(
                    x => x.IsActive && x.Type == type && x.Name == categoryName, cancellationToken);
                if (category is null) throw new InvalidOperationException("The selected ledger category is not configured.");
                _db.Transactions.Add(new Transaction
                {
                    UserId = userId,
                    Type = type,
                    Amount = amount,
                    ExpenseCategoryId = category.Id,
                    TransactionDate = payload.OccurredAt?.UtcDateTime ?? DateTime.UtcNow,
                    Description = "Recorded after explicit assistant approval",
                    AssistantActionId = action.Id
                });
                return "Ledger entry saved after your approval.";
            }
            case AssistantIntentKind.CreateLending:
            case AssistantIntentKind.CreateBorrowing:
                _db.Loans.Add(new Loan
                {
                    UserId = userId,
                    Direction = kind == AssistantIntentKind.CreateLending ? "Lent" : "Borrowed",
                    PrincipalAmount = amount,
                    RepaidAmount = 0,
                    Counterparty = payload.Person!,
                    DueDate = null,
                    CreatedAt = payload.OccurredAt?.UtcDateTime ?? DateTime.UtcNow,
                    AssistantActionId = action.Id
                });
                return "Lending record saved after your approval.";
            case AssistantIntentKind.RecordRepayment:
            {
                var loan = await _db.Loans.FirstOrDefaultAsync(x =>
                    x.Id == payload.LoanId && x.UserId == userId && x.IsActive, cancellationToken);
                if (loan is null) throw new InvalidOperationException("The selected loan was not found.");
                if (amount > loan.PrincipalAmount - loan.RepaidAmount)
                    throw new InvalidOperationException("The repayment exceeds the remaining amount.");
                loan.RepaidAmount += amount;
                loan.UpdatedAt = DateTime.UtcNow;
                _db.LoanRepayments.Add(new LoanRepayment
                {
                    LoanId = loan.Id,
                    Amount = amount,
                    RepaymentDate = payload.OccurredAt?.UtcDateTime ?? DateTime.UtcNow
                });
                var categoryType = loan.Direction == "Borrowed" ? "Expense" : "Income";
                var categoryName = categoryType == "Income" ? "Income" : "Other";
                var category = await _db.ExpenseCategories.FirstOrDefaultAsync(
                    x => x.IsActive && x.Type == categoryType && x.Name == categoryName, cancellationToken);
                if (category is null) throw new InvalidOperationException("The repayment category is not configured.");
                _db.Transactions.Add(new Transaction
                {
                    UserId = userId,
                    Type = categoryType,
                    Amount = amount,
                    ExpenseCategoryId = category.Id,
                    TransactionDate = payload.OccurredAt?.UtcDateTime ?? DateTime.UtcNow,
                    Description = $"Repayment recorded for {loan.Counterparty}",
                    AssistantActionId = action.Id
                });
                return "Repayment and remaining balance updated after your approval.";
            }
            case AssistantIntentKind.CreateReminder:
                _db.LifeReminders.Add(new LifeReminder
                {
                    UserId = userId,
                    Title = payload.ReminderTitle!,
                    RemindAt = payload.DueAt!.Value.UtcDateTime,
                    SourceType = "Assistant",
                    Status = "Pending",
                    AssistantActionId = action.Id
                });
                return "Reminder saved after your approval.";
            default:
                throw new InvalidOperationException("This assistant action is not supported.");
        }
    }

    private async Task<ActionResult<ApiResponse<AssistantMessageResponse>>> CancelPendingActionAsync(
        Guid actionId, Guid userId, string language, CancellationToken cancellationToken)
    {
        var action = await _db.AIActionRequests.FirstOrDefaultAsync(
            x => x.Id == actionId && x.UserId == userId && x.IsActive && x.Status == "PendingApproval",
            cancellationToken);
        if (action is null) return NotFound();
        action.Status = "Cancelled";
        action.UpdatedAt = DateTime.UtcNow;
        _db.AIActionApprovals.Add(new AIActionApproval
        {
            ActionRequestId = action.Id,
            UserId = userId,
            Decision = "Rejected",
            DecisionAt = DateTime.UtcNow
        });
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException error) when (
            error.InnerException is SqlException sqlError && sqlError.Number is 2601 or 2627)
        {
            return Conflict(new ApiResponse<AssistantMessageResponse>(false,
                "Action already processed", null, new[] { "This action has already been cancelled or approved" }));
        }
        var message = language == "hi" ? "कार्रवाई रद्द कर दी गई। कुछ भी सेव नहीं हुआ।" : "Action cancelled. Nothing was saved.";
        return Ok(Envelope(new AssistantMessageResponse("cancelled", message, true, null, false, null)));
    }

    private static AssistantMessageResponse Clarification(AssistantIntentKind kind, string language, string detail)
    {
        var prefix = language == "hi" ? "कृपया पहले विवरण स्पष्ट करें: " : "Please clarify before I prepare an action: ";
        return new AssistantMessageResponse(kind.ToString(), prefix + detail, true, null, false, null);
    }

    private static bool IsActionIntent(AssistantIntentKind kind) => kind is
        AssistantIntentKind.CreateIncome or AssistantIntentKind.CreateExpense or
        AssistantIntentKind.CreateLending or AssistantIntentKind.CreateBorrowing or
        AssistantIntentKind.RecordRepayment or AssistantIntentKind.CreateReminder;

    private static string? ValidateAction(AssistantActionPayload payload)
    {
        if (!Enum.TryParse<AssistantIntentKind>(payload.Kind, out var kind) || !IsActionIntent(kind))
            return "This action type is not supported.";
        if (kind is AssistantIntentKind.CreateIncome or AssistantIntentKind.CreateExpense or
            AssistantIntentKind.CreateLending or AssistantIntentKind.CreateBorrowing or AssistantIntentKind.RecordRepayment)
        {
            if (payload.Amount is null or <= 0 or > MaximumAmount)
                return "Provide a positive amount no greater than the supported limit.";
            if (payload.OccurredAt is null)
                return "Confirm the transaction date.";
        }
        if (kind is AssistantIntentKind.CreateLending or AssistantIntentKind.CreateBorrowing or AssistantIntentKind.RecordRepayment)
        {
            if (string.IsNullOrWhiteSpace(payload.Person) || payload.Person.Trim().Length > 40)
                return "Provide the person's name.";
        }
        if (kind == AssistantIntentKind.RecordRepayment && payload.LoanId is null)
            return "Select an outstanding loan to repay.";
        if (kind == AssistantIntentKind.CreateExpense &&
            (string.IsNullOrWhiteSpace(payload.Category) || payload.Category.Trim().Length > 100))
            return "Select an expense category.";
        if (kind == AssistantIntentKind.CreateReminder &&
            (string.IsNullOrWhiteSpace(payload.ReminderTitle) || payload.ReminderTitle.Trim().Length > 200 ||
             payload.DueAt is null || payload.DueAt <= DateTimeOffset.UtcNow))
            return "Provide a reminder title and a future date and time.";
        return null;
    }

    private static AssistantActionPreview Preview(Guid id, AssistantActionPayload payload) =>
        new(id, payload.Kind, payload.Amount, payload.Person, payload.Category, payload.DueAt,
            payload.ReminderTitle, payload.OccurredAt ?? payload.DueAt);

    private static AssistantActionPayload? DeserializePayload(string value)
    {
        try
        {
            return JsonSerializer.Deserialize<AssistantActionPayload>(value,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static ApiResponse<AssistantMessageResponse> Envelope(AssistantMessageResponse response) =>
        new(true, "Assistant response", response, Array.Empty<string>());

    private bool TryGetUserId(out Guid userId)
    {
        var subject = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(subject, out userId);
    }
}
