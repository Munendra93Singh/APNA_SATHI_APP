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
[Route("api/v1/farmer")]
public sealed class FarmerController : ControllerBase
{
    private const decimal MaximumAmount = 9999999999999999.99m;
    private readonly ApnaSathiDbContext _db;
    public FarmerController(ApnaSathiDbContext db) => _db = db;

    public sealed record ExpenseRequest(string Category, decimal Amount, DateTimeOffset ExpenseDate, string? Description);
    public sealed record SaleRequest(string CropName, decimal Quantity, decimal Amount, DateTimeOffset SaleDate);
    public sealed record CropIssueRequest(string CropName, string Symptoms);
    public sealed record ExpenseResponse(Guid Id, string Category, decimal Amount, DateTime ExpenseDate, string? Description);
    public sealed record SaleResponse(Guid Id, string CropName, decimal Quantity, decimal Amount, DateTime SaleDate);
    public sealed record CropIssueResponse(Guid Id, string CropName, string Symptoms, string Status, DateTime CreatedAt);

    [HttpGet("summary")]
    public async Task<ActionResult<ApiResponse<object>>> Summary(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var profileId = await _db.FarmerProfiles.AsNoTracking()
            .Where(x => x.UserId == userId && x.IsActive)
            .Select(x => (Guid?)x.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (!profileId.HasValue)
            return Ok(new ApiResponse<object>(true, "Farming records retrieved",
                new { expenses = Array.Empty<ExpenseResponse>(), sales = Array.Empty<SaleResponse>(), totalExpenses = 0m, totalSales = 0m, profitLoss = 0m },
                Array.Empty<string>()));

        var expenses = await _db.FarmingExpenses.AsNoTracking()
            .Where(x => x.FarmerProfileId == profileId && x.IsActive)
            .OrderByDescending(x => x.ExpenseDate)
            .Select(x => new ExpenseResponse(x.Id, x.Category, x.Amount, x.ExpenseDate, x.Description))
            .ToListAsync(cancellationToken);
        var sales = await _db.FarmingSales.AsNoTracking()
            .Where(x => x.FarmerProfileId == profileId && x.IsActive)
            .OrderByDescending(x => x.SaleDate)
            .Select(x => new SaleResponse(x.Id, x.Crop.Name, x.Quantity, x.Amount, x.SaleDate))
            .ToListAsync(cancellationToken);
        var totalExpenses = expenses.Sum(x => x.Amount);
        var totalSales = sales.Sum(x => x.Amount);
        return Ok(new ApiResponse<object>(true, "Farming records retrieved",
            new { expenses, sales, totalExpenses, totalSales, profitLoss = totalSales - totalExpenses },
            Array.Empty<string>()));
    }

    [HttpPost("expenses")]
    public async Task<ActionResult<ApiResponse<ExpenseResponse>>> CreateExpense(
        ExpenseRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        if (string.IsNullOrWhiteSpace(request.Category) || request.Category.Trim().Length > 50 ||
            request.Amount <= 0 || request.Amount > MaximumAmount || request.ExpenseDate == default ||
            (request.Description?.Length ?? 0) > 500)
            return BadRequest(new ApiResponse<ExpenseResponse>(false, "Validation failed", null,
                new[] { "Provide a category, positive amount, date and description up to 500 characters" }));

        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);
        var expense = new FarmingExpense
        {
            FarmerProfileId = profile.Id,
            Category = request.Category.Trim(),
            Amount = request.Amount,
            ExpenseDate = request.ExpenseDate.UtcDateTime,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim()
        };
        _db.FarmingExpenses.Add(expense);
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<ExpenseResponse>(true, "Farming expense saved",
            new ExpenseResponse(expense.Id, expense.Category, expense.Amount, expense.ExpenseDate, expense.Description),
            Array.Empty<string>()));
    }

    [HttpPost("sales")]
    public async Task<ActionResult<ApiResponse<SaleResponse>>> CreateSale(
        SaleRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        if (string.IsNullOrWhiteSpace(request.CropName) || request.CropName.Trim().Length > 100 ||
            request.Quantity <= 0 || request.Amount <= 0 || request.Amount > MaximumAmount ||
            request.SaleDate == default)
            return BadRequest(new ApiResponse<SaleResponse>(false, "Validation failed", null,
                new[] { "Provide a crop, positive quantity and amount, and a sale date" }));

        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);
        var cropName = request.CropName.Trim();
        var crop = await _db.Crops.FirstOrDefaultAsync(
            x => x.Name.ToLower() == cropName.ToLower() && x.IsActive, cancellationToken);
        if (crop is null)
        {
            crop = new Crop { Name = cropName };
            _db.Crops.Add(crop);
        }
        var sale = new FarmingSale
        {
            FarmerProfileId = profile.Id,
            Crop = crop,
            Quantity = request.Quantity,
            Amount = request.Amount,
            SaleDate = request.SaleDate.UtcDateTime
        };
        _db.FarmingSales.Add(sale);
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<SaleResponse>(true, "Farming sale saved",
            new SaleResponse(sale.Id, crop.Name, sale.Quantity, sale.Amount, sale.SaleDate),
            Array.Empty<string>()));
    }

    [HttpGet("crop-issues")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CropIssueResponse>>>> CropIssues(
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var items = await _db.CropIssueReports.AsNoTracking()
            .Where(x => x.UserId == userId && x.IsActive)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new CropIssueResponse(x.Id, x.CropName, x.Symptoms, x.Status, x.CreatedAt))
            .ToListAsync(cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<CropIssueResponse>>(
            true, "Crop issue reports retrieved", items, Array.Empty<string>()));
    }

    [HttpPost("crop-issues")]
    public async Task<ActionResult<ApiResponse<CropIssueResponse>>> CreateCropIssue(
        CropIssueRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        if (string.IsNullOrWhiteSpace(request.CropName) || request.CropName.Trim().Length > 100 ||
            string.IsNullOrWhiteSpace(request.Symptoms) || request.Symptoms.Trim().Length > 2000)
            return BadRequest(new ApiResponse<CropIssueResponse>(false, "Validation failed", null,
                new[] { "Provide a crop name and symptom description up to 2000 characters" }));
        var report = new CropIssueReport
        {
            UserId = userId,
            CropName = request.CropName.Trim(),
            Symptoms = request.Symptoms.Trim()
        };
        _db.CropIssueReports.Add(report);
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<CropIssueResponse>(true, "Crop issue report saved",
            new CropIssueResponse(report.Id, report.CropName, report.Symptoms, report.Status, report.CreatedAt),
            Array.Empty<string>()));
    }

    private async Task<FarmerProfile> GetOrCreateProfileAsync(Guid userId, CancellationToken cancellationToken)
    {
        var profile = await _db.FarmerProfiles.FirstOrDefaultAsync(
            x => x.UserId == userId && x.IsActive, cancellationToken);
        if (profile is not null) return profile;
        profile = new FarmerProfile { UserId = userId };
        _db.FarmerProfiles.Add(profile);
        await _db.SaveChangesAsync(cancellationToken);
        return profile;
    }

    private bool TryGetUserId(out Guid userId)
    {
        var subject = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ??
            User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(subject, out userId);
    }
}
