using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ApnaSathi.API.Models;
using ApnaSathi.Domain;
using ApnaSathi.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApnaSathi.API.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
public sealed class TransactionsController : ControllerBase
{
    private const decimal MaximumAmount = 9999999999999999.99m;
    private readonly ApnaSathiDbContext _db;
    public TransactionsController(ApnaSathiDbContext db) => _db = db;

    public sealed record TransactionRequest(string Type, decimal Amount, Guid CategoryId, DateTimeOffset TransactionDate, string? Description);
    public sealed record CategoryResponse(Guid Id, string Name, string Type);
    public sealed record TransactionResponse(Guid Id, string Type, decimal Amount, Guid CategoryId, string CategoryName,
        DateTime TransactionDate, string? Description);
    public sealed record TransactionListResponse(IReadOnlyList<TransactionResponse> Items, int Total,
        decimal Income, decimal Expenses, decimal Balance);

    [HttpGet("categories")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CategoryResponse>>>> GetCategories(CancellationToken cancellationToken)
    {
        var categories = await _db.ExpenseCategories.AsNoTracking().Where(x => x.IsActive)
            .OrderBy(x => x.Type).ThenBy(x => x.Name)
            .Select(x => new CategoryResponse(x.Id, x.Name, x.Type))
            .ToListAsync(cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<CategoryResponse>>(true, "Transaction categories retrieved",
            categories, Array.Empty<string>()));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<TransactionListResponse>>> Get(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] DateTimeOffset? fromDate = null,
        [FromQuery] DateTimeOffset? toDate = null,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        if (fromDate.HasValue && toDate.HasValue && fromDate.Value >= toDate.Value)
            return BadRequest(new ApiResponse<TransactionListResponse>(false, "Validation failed", null,
                new[] { "fromDate must be earlier than toDate" }));

        var query = _db.Transactions.AsNoTracking()
            .Where(x => x.UserId == userId && x.IsActive);
        if (fromDate.HasValue) query = query.Where(x => x.TransactionDate >= fromDate.Value.UtcDateTime);
        if (toDate.HasValue) query = query.Where(x => x.TransactionDate < toDate.Value.UtcDateTime);

        var total = await query.CountAsync(cancellationToken);
        var income = await query.Where(x => x.Type == "Income")
            .SumAsync(x => (decimal?)x.Amount, cancellationToken) ?? 0;
        var expenses = await query.Where(x => x.Type == "Expense")
            .SumAsync(x => (decimal?)x.Amount, cancellationToken) ?? 0;
        var safePage = Math.Clamp(page, 1, 100000);
        var safePageSize = Math.Clamp(pageSize, 1, 100);
        var items = await query.OrderByDescending(x => x.TransactionDate)
            .ThenByDescending(x => x.CreatedAt)
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .Select(x => new TransactionResponse(x.Id, x.Type, x.Amount, x.ExpenseCategoryId,
                x.Category!.Name, x.TransactionDate, x.Description))
            .ToListAsync(cancellationToken);

        return Ok(new ApiResponse<TransactionListResponse>(true, "Transactions retrieved",
            new TransactionListResponse(items, total, income, expenses, income - expenses), Array.Empty<string>()));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<TransactionResponse>>> Create(
        TransactionRequest request, CancellationToken cancellationToken)
    {
        if (request.Amount <= 0 || request.Amount > MaximumAmount || request.Type is not ("Income" or "Expense") ||
            request.CategoryId == Guid.Empty || request.TransactionDate == default ||
            (request.Description?.Length ?? 0) > 500)
            return BadRequest(new ApiResponse<TransactionResponse>(false, "Validation failed", null,
                new[] { "Provide a positive amount, valid type, category, date, and description up to 500 characters" }));
        if (!TryGetUserId(out var userId)) return Unauthorized();

        var category = await _db.ExpenseCategories.FirstOrDefaultAsync(
            x => x.Id == request.CategoryId && x.IsActive && x.Type == request.Type, cancellationToken);
        if (category is null)
            return BadRequest(new ApiResponse<TransactionResponse>(false, "Validation failed", null,
                new[] { "Select an active category for this transaction type" }));

        var entity = new Transaction
        {
            UserId = userId,
            Type = request.Type,
            Amount = request.Amount,
            ExpenseCategoryId = category.Id,
            Category = category,
            TransactionDate = request.TransactionDate.UtcDateTime,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim()
        };
        _db.Transactions.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);

        var response = new TransactionResponse(entity.Id, entity.Type, entity.Amount, entity.ExpenseCategoryId,
            category.Name, entity.TransactionDate, entity.Description);
        return Ok(new ApiResponse<TransactionResponse>(true, "Transaction created", response, Array.Empty<string>()));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var entity = await _db.Transactions.FirstOrDefaultAsync(
            x => x.Id == id && x.UserId == userId && x.IsActive, cancellationToken);
        if (entity is null) return NotFound();
        entity.IsActive = false;
        entity.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Transaction deleted", null, Array.Empty<string>()));
    }

    private bool TryGetUserId(out Guid userId)
    {
        var subject = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(subject, out userId);
    }
}
