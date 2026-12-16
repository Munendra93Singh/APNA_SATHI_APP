using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ApnaSathi.API.Models;
using ApnaSathi.Application.Reminders;
using ApnaSathi.Domain;
using ApnaSathi.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApnaSathi.API.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/life")]
public sealed class LifeController : ControllerBase
{
    private const decimal MaximumAmount = 9999999999999999.99m;
    private readonly ApnaSathiDbContext _db;
    private readonly IReminderService _reminders;

    public LifeController(ApnaSathiDbContext db, IReminderService reminders)
    {
        _db = db;
        _reminders = reminders;
    }

    public sealed record LifeTaskRequest(string Title, string? Description, DateTimeOffset DueAt, string? Priority);
    public sealed record LifeReminderRequest(string Title, string? Description, DateTimeOffset RemindAt);
    public sealed record LifeReminderStatusRequest(string Status);
    public sealed record UserMemoryRequest(string Key, string Value);
    public sealed record LifeDocumentRequest(string Title, string Category, DateTimeOffset? ExpiryDate);
    public sealed record FamilyGroupRequest(string Name);
    public sealed record LoanRequest(string Direction, string Counterparty, decimal PrincipalAmount, DateTimeOffset? DueDate);
    public sealed record LoanRepaymentRequest(decimal Amount, DateTimeOffset? RepaymentDate);

    [HttpGet("today")]
    public async Task<ActionResult<ApiResponse<object>>> Today(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var now = DateTime.UtcNow;
        var tomorrow = now.Date.AddDays(1);

        var tasks = await _db.LifeTasks.AsNoTracking()
            .Where(x => x.UserId == userId && x.IsActive && x.Status != "Completed" && x.DueAt < tomorrow)
            .OrderBy(x => x.DueAt).Take(20)
            .Select(x => new { x.Id, x.Title, x.Description, x.DueAt, x.Priority, x.Status })
            .ToListAsync(cancellationToken);
        var reminders = await _db.LifeReminders.AsNoTracking()
            .Where(x => x.UserId == userId && x.IsActive && !x.IsDismissed && x.RemindAt < tomorrow)
            .OrderBy(x => x.RemindAt).Take(20)
            .Select(x => new { x.Id, x.Title, x.Description, x.RemindAt, x.SourceType })
            .ToListAsync(cancellationToken);
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var transactions = _db.Transactions.AsNoTracking().Where(x => x.UserId == userId && x.IsActive && x.TransactionDate >= monthStart);
        var income = await transactions.Where(x => x.Type == "Income").SumAsync(x => (decimal?)x.Amount, cancellationToken) ?? 0;
        var expenses = await transactions.Where(x => x.Type == "Expense").SumAsync(x => (decimal?)x.Amount, cancellationToken) ?? 0;
        var outstandingLoans = await _db.Loans.AsNoTracking().Where(x =>
                x.UserId == userId && x.IsActive && x.PrincipalAmount > x.RepaidAmount)
            .SumAsync(x => (decimal?)(x.PrincipalAmount - x.RepaidAmount), cancellationToken) ?? 0;

        return Ok(new ApiResponse<object>(true, "Today's life summary retrieved",
            new { tasks, reminders, outstandingLoans, finance = new { income, expenses, balance = income - expenses } },
            Array.Empty<string>()));
    }

    [HttpGet("tasks")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<LifeTask>>>> Tasks(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var items = await _db.LifeTasks.AsNoTracking().Where(x => x.UserId == userId && x.IsActive)
            .OrderBy(x => x.DueAt).ToListAsync(cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<LifeTask>>(true, "Tasks retrieved", items, Array.Empty<string>()));
    }

    [HttpPost("tasks")]
    public async Task<ActionResult<ApiResponse<LifeTask>>> CreateTask(LifeTaskRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length > 200 ||
            (request.Description?.Length ?? 0) > 1000 ||
            request.Priority is not (null or "" or "Low" or "Normal" or "High"))
            return BadRequest(new ApiResponse<LifeTask>(false, "Validation failed", null,
                new[] { "Provide a valid title, description, due date and priority" }));

        var entity = new LifeTask
        {
            UserId = userId,
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            DueAt = request.DueAt.UtcDateTime,
            Priority = request.Priority is null or "" ? "Normal" : request.Priority
        };
        _db.LifeTasks.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<LifeTask>(true, "Task created", entity, Array.Empty<string>()));
    }

    [HttpPatch("tasks/{id:guid}/complete")]
    public async Task<IActionResult> CompleteTask(Guid id, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var task = await _db.LifeTasks.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId && x.IsActive, cancellationToken);
        if (task is null) return NotFound();
        task.Status = "Completed";
        task.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Task completed", null, Array.Empty<string>()));
    }

    [HttpDelete("tasks/{id:guid}")]
    public async Task<IActionResult> DeleteTask(Guid id, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var task = await _db.LifeTasks.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId && x.IsActive, cancellationToken);
        if (task is null) return NotFound();
        task.IsActive = false;
        task.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Task deleted", null, Array.Empty<string>()));
    }

    [HttpGet("reminders")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<LifeReminder>>>> Reminders(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var items = await _reminders.GetPendingAsync(userId, cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<LifeReminder>>(true, "Reminders retrieved", items, Array.Empty<string>()));
    }

    [HttpPost("reminders")]
    public async Task<ActionResult<ApiResponse<LifeReminder>>> CreateReminder(LifeReminderRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length > 200 ||
            (request.Description?.Length ?? 0) > 1000 || request.RemindAt <= DateTimeOffset.UtcNow)
            return BadRequest(new ApiResponse<LifeReminder>(false, "Validation failed", null,
                new[] { "Provide a valid title and a future reminder time" }));
        var entity = await _reminders.CreateAsync(userId, request.Title, request.Description,
            request.RemindAt, cancellationToken);
        return Ok(new ApiResponse<LifeReminder>(true, "Reminder created", entity, Array.Empty<string>()));
    }

    [HttpPatch("reminders/{id:guid}/status")]
    public async Task<IActionResult> UpdateReminderStatus(
        Guid id, LifeReminderStatusRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        if (request.Status is not ("Completed" or "Cancelled"))
            return BadRequest(new ApiResponse<object>(false, "Validation failed", null,
                new[] { "Reminder status must be Completed or Cancelled" }));
        var exists = await _db.LifeReminders.AsNoTracking().AnyAsync(
            x => x.Id == id && x.UserId == userId && x.IsActive, cancellationToken);
        if (!exists) return NotFound();
        var reminder = await _reminders.SetStatusAsync(userId, id, request.Status, cancellationToken);
        if (reminder is null)
            return Conflict(new ApiResponse<object>(false, "Reminder already closed", null,
                new[] { "This reminder is already completed or cancelled" }));
        return Ok(new ApiResponse<object>(true, "Reminder status updated", null, Array.Empty<string>()));
    }

    [HttpGet("notifications")]
    public async Task<ActionResult<ApiResponse<object>>> Notifications(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var items = await _db.Notifications.AsNoTracking()
            .Where(x => x.UserId == userId && x.IsActive)
            .OrderByDescending(x => x.CreatedAt)
            .Take(50)
            .Select(x => new { x.Id, x.Title, x.Message, x.IsRead, x.CreatedAt })
            .ToListAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Notifications retrieved", new { items }, Array.Empty<string>()));
    }

    [HttpPatch("notifications/{id:guid}/read")]
    public async Task<IActionResult> MarkNotificationRead(Guid id, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var notification = await _db.Notifications.FirstOrDefaultAsync(
            x => x.Id == id && x.UserId == userId && x.IsActive, cancellationToken);
        if (notification is null) return NotFound();
        notification.IsRead = true;
        notification.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Notification marked as read", null, Array.Empty<string>()));
    }

    [HttpGet("loans")]
    public async Task<ActionResult<ApiResponse<object>>> Loans(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var items = await _db.Loans.AsNoTracking()
            .Where(x => x.UserId == userId && x.IsActive)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new
            {
                x.Id,
                x.Direction,
                x.Counterparty,
                x.PrincipalAmount,
                x.RepaidAmount,
                RemainingAmount = x.PrincipalAmount - x.RepaidAmount,
                x.DueDate,
                x.CreatedAt
            })
            .ToListAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Loans retrieved", new { items }, Array.Empty<string>()));
    }

    [HttpPost("loans")]
    public async Task<ActionResult<ApiResponse<object>>> CreateLoan(
        LoanRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        if (request.Direction is not ("Lent" or "Borrowed") ||
            string.IsNullOrWhiteSpace(request.Counterparty) || request.Counterparty.Trim().Length > 120 ||
            request.PrincipalAmount <= 0 || request.PrincipalAmount > MaximumAmount)
            return BadRequest(new ApiResponse<object>(false, "Validation failed", null,
                new[] { "Provide a valid lending direction, person and positive amount" }));

        var loan = new Loan
        {
            UserId = userId,
            Direction = request.Direction,
            Counterparty = request.Counterparty.Trim(),
            PrincipalAmount = request.PrincipalAmount,
            DueDate = request.DueDate?.UtcDateTime
        };
        _db.Loans.Add(loan);
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Loan record saved",
            new
            {
                loan.Id, loan.Direction, loan.Counterparty, loan.PrincipalAmount,
                loan.RepaidAmount, RemainingAmount = loan.PrincipalAmount - loan.RepaidAmount, loan.DueDate
            }, Array.Empty<string>()));
    }

    [HttpGet("loans/{id:guid}/repayments")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<LoanRepayment>>>> Repayments(
        Guid id, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var ownsLoan = await _db.Loans.AsNoTracking().AnyAsync(
            x => x.Id == id && x.UserId == userId && x.IsActive, cancellationToken);
        if (!ownsLoan) return NotFound();
        var items = await _db.LoanRepayments.AsNoTracking()
            .Where(x => x.LoanId == id && x.IsActive)
            .OrderByDescending(x => x.RepaymentDate)
            .ToListAsync(cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<LoanRepayment>>(true, "Repayments retrieved", items,
            Array.Empty<string>()));
    }

    [HttpPost("loans/{id:guid}/repayments")]
    public async Task<ActionResult<ApiResponse<object>>> RecordRepayment(
        Guid id, LoanRepaymentRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        if (request.Amount <= 0 || request.Amount > MaximumAmount)
            return BadRequest(new ApiResponse<object>(false, "Validation failed", null,
                new[] { "Repayment amount must be positive" }));

        var loan = await _db.Loans.FirstOrDefaultAsync(
            x => x.Id == id && x.UserId == userId && x.IsActive, cancellationToken);
        if (loan is null) return NotFound();
        var remaining = loan.PrincipalAmount - loan.RepaidAmount;
        if (request.Amount > remaining)
            return BadRequest(new ApiResponse<object>(false, "Validation failed", null,
                new[] { "Repayment cannot exceed the remaining loan balance" }));

        var categoryType = loan.Direction == "Borrowed" ? "Expense" : "Income";
        var categoryName = categoryType == "Income" ? "Income" : "Other";
        var category = await _db.ExpenseCategories.FirstOrDefaultAsync(
            x => x.IsActive && x.Type == categoryType && x.Name == categoryName, cancellationToken);
        if (category is null)
            return Conflict(new ApiResponse<object>(false, "Repayment unavailable", null,
                new[] { "The required ledger category is not configured" }));

        var repaymentDate = request.RepaymentDate?.UtcDateTime ?? DateTime.UtcNow;
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        loan.RepaidAmount += request.Amount;
        loan.UpdatedAt = DateTime.UtcNow;
        _db.LoanRepayments.Add(new LoanRepayment
        {
            LoanId = loan.Id,
            Amount = request.Amount,
            RepaymentDate = repaymentDate
        });
        _db.Transactions.Add(new Transaction
        {
            UserId = userId,
            Type = categoryType,
            Amount = request.Amount,
            ExpenseCategoryId = category.Id,
            TransactionDate = repaymentDate,
            Description = $"Repayment recorded for {loan.Counterparty}"
        });
        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Repayment saved",
            new { loan.Id, loan.PrincipalAmount, loan.RepaidAmount, RemainingAmount = loan.PrincipalAmount - loan.RepaidAmount },
            Array.Empty<string>()));
    }

    [HttpGet("memories")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<UserMemory>>>> Memories(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var items = await _db.UserMemories.AsNoTracking().Where(x => x.UserId == userId && x.IsActive)
            .OrderBy(x => x.Key).ToListAsync(cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<UserMemory>>(true, "Saved information retrieved", items, Array.Empty<string>()));
    }

    [HttpPut("memories")]
    public async Task<ActionResult<ApiResponse<UserMemory>>> SaveMemory(UserMemoryRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        if (string.IsNullOrWhiteSpace(request.Key) || request.Key.Trim().Length > 100 ||
            string.IsNullOrWhiteSpace(request.Value) || request.Value.Trim().Length > 2000)
            return BadRequest(new ApiResponse<UserMemory>(false, "Validation failed", null,
                new[] { "Provide a valid memory key and value" }));
        var key = request.Key.Trim();
        var memory = await _db.UserMemories.FirstOrDefaultAsync(x => x.UserId == userId && x.Key == key && x.IsActive, cancellationToken);
        if (memory is null)
        {
            memory = new UserMemory { UserId = userId, Key = key };
            _db.UserMemories.Add(memory);
        }
        memory.Value = request.Value.Trim();
        memory.PersonalizationEnabled = true;
        memory.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<UserMemory>(true, "Saved information updated", memory, Array.Empty<string>()));
    }

    [HttpDelete("memories/{key}")]
    public async Task<IActionResult> DeleteMemory(string key, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var memory = await _db.UserMemories.FirstOrDefaultAsync(x =>
            x.UserId == userId && x.Key == key && x.IsActive, cancellationToken);
        if (memory is null) return NotFound();
        memory.IsActive = false;
        memory.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Saved information deleted", null, Array.Empty<string>()));
    }

    [HttpGet("documents")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<LifeDocument>>>> Documents(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var items = await _db.LifeDocuments.AsNoTracking()
            .Where(x => x.UserId == userId && x.IsActive)
            .OrderBy(x => x.ExpiryDate).ToListAsync(cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<LifeDocument>>(true, "Document metadata retrieved", items, Array.Empty<string>()));
    }

    [HttpPost("documents")]
    public async Task<ActionResult<ApiResponse<LifeDocument>>> CreateDocument(LifeDocumentRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length > 200 ||
            string.IsNullOrWhiteSpace(request.Category) || request.Category.Trim().Length > 50)
            return BadRequest(new ApiResponse<LifeDocument>(false, "Validation failed", null,
                new[] { "Provide a document title and category" }));
        var entity = new LifeDocument
        {
            UserId = userId,
            Title = request.Title.Trim(),
            Category = request.Category.Trim(),
            ExpiryDate = request.ExpiryDate?.UtcDateTime
        };
        _db.LifeDocuments.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<LifeDocument>(true, "Document metadata created", entity, Array.Empty<string>()));
    }

    [HttpDelete("documents/{id:guid}")]
    public async Task<IActionResult> DeleteDocument(Guid id, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var document = await _db.LifeDocuments.FirstOrDefaultAsync(
            x => x.Id == id && x.UserId == userId && x.IsActive, cancellationToken);
        if (document is null) return NotFound();
        document.IsActive = false;
        document.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Document metadata deleted", null, Array.Empty<string>()));
    }

    [HttpGet("family")]
    public async Task<ActionResult<ApiResponse<object>>> Families(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var items = await _db.FamilyGroups.AsNoTracking()
            .Where(x => x.OwnerUserId == userId ||
                _db.FamilyMembers.Any(member => member.FamilyGroupId == x.Id && member.UserId == userId))
            .OrderBy(x => x.Name)
            .Select(x => new
            {
                x.Id,
                x.Name,
                IsOwner = x.OwnerUserId == userId,
                MemberCount = _db.FamilyMembers.Count(member => member.FamilyGroupId == x.Id)
            })
            .ToListAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Family circles retrieved", items, Array.Empty<string>()));
    }

    [HttpPost("family")]
    public async Task<ActionResult<ApiResponse<FamilyGroup>>> CreateFamily(FamilyGroupRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length > 120)
            return BadRequest(new ApiResponse<FamilyGroup>(false, "Validation failed", null,
                new[] { "Provide a family name up to 120 characters" }));
        var family = new FamilyGroup { OwnerUserId = userId, Name = request.Name.Trim() };
        _db.FamilyGroups.Add(family);
        _db.FamilyMembers.Add(new FamilyMember { FamilyGroup = family, UserId = userId, Role = "Owner" });
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<FamilyGroup>(true, "Family circle created", family, Array.Empty<string>()));
    }

    private bool TryGetUserId(out Guid userId)
    {
        var subject = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(subject, out userId);
    }
}
