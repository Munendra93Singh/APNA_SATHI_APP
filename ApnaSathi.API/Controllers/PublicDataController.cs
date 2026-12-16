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
[Route("api/v1")]
public sealed class PublicDataController : ControllerBase
{
    private readonly ApnaSathiDbContext _db;
    public PublicDataController(ApnaSathiDbContext db) => _db = db;

    [HttpGet("mandi-prices")]
    public async Task<IActionResult> MandiPrices(
        [FromQuery] string? district, [FromQuery] string? mandi, [FromQuery] string? crop,
        CancellationToken cancellationToken)
    {
        var query = _db.MandiPrices.AsNoTracking()
            .Include(x => x.Mandi).ThenInclude(x => x.District)
            .Include(x => x.Crop)
            .Where(x => x.IsActive);
        if (!string.IsNullOrWhiteSpace(district))
            query = query.Where(x => x.Mandi.District.Name.Contains(district.Trim()));
        if (!string.IsNullOrWhiteSpace(mandi))
            query = query.Where(x => x.Mandi.Name.Contains(mandi.Trim()));
        if (!string.IsNullOrWhiteSpace(crop))
            query = query.Where(x => x.Crop.Name.Contains(crop.Trim()));
        var items = await query.OrderByDescending(x => x.PriceDate).Take(100)
            .Select(x => new
            {
                x.Id,
                Crop = x.Crop.Name,
                Mandi = x.Mandi.Name,
                District = x.Mandi.District.Name,
                x.MinimumPrice,
                x.MaximumPrice,
                x.ModalPrice,
                x.PriceDate,
                x.DataSource
            })
            .ToListAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Mandi prices retrieved",
            new { items, isLiveData = false, notice = "Market data is not live unless an approved provider is configured." },
            Array.Empty<string>()));
    }

    [HttpGet("jobs")]
    public async Task<IActionResult> Jobs(
        [FromQuery] string? search, [FromQuery] string? location,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _db.Jobs.AsNoTracking().Include(x => x.Employer)
            .Where(x => x.IsActive && x.IsVerified);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.Title.Contains(term) ||
                (x.Description != null && x.Description.Contains(term)));
        }
        if (!string.IsNullOrWhiteSpace(location))
        {
            var term = location.Trim();
            query = query.Where(x => x.Location.Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var safePage = Math.Max(page, 1);
        var safePageSize = Math.Clamp(pageSize, 1, 100);
        var items = await query.OrderByDescending(x => x.CreatedAt)
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .Select(x => new
            {
                x.Id,
                x.Title,
                x.Location,
                x.Salary,
                x.JobType,
                x.Description,
                CompanyName = x.Employer.CompanyName
            })
            .ToListAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Jobs retrieved", new { items, total }, Array.Empty<string>()));
    }

    [Authorize]
    [HttpGet("jobs/my-applications")]
    public async Task<IActionResult> MyJobApplications(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var items = await _db.JobApplications.AsNoTracking()
            .Where(x => x.ApplicantUserId == userId && x.IsActive)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new { x.Id, x.JobId, JobTitle = x.Job.Title, x.Status, x.CreatedAt })
            .ToListAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Your job applications retrieved",
            new { items }, Array.Empty<string>()));
    }

    [Authorize]
    [HttpPost("jobs/{id:guid}/apply")]
    public async Task<IActionResult> ApplyForJob(Guid id, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var jobExists = await _db.Jobs.AnyAsync(
            x => x.Id == id && x.IsActive && x.IsVerified, cancellationToken);
        if (!jobExists) return NotFound();
        var existing = await _db.JobApplications.AnyAsync(
            x => x.JobId == id && x.ApplicantUserId == userId && x.IsActive, cancellationToken);
        if (existing)
            return Conflict(new ApiResponse<object>(false, "Already applied", null,
                new[] { "You have already applied for this job" }));

        var application = new JobApplication { JobId = id, ApplicantUserId = userId };
        _db.JobApplications.Add(application);
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Application submitted",
            new { application.Id, application.JobId, application.Status, application.CreatedAt }, Array.Empty<string>()));
    }

    [HttpGet("government-schemes")]
    public async Task<IActionResult> Schemes([FromQuery] string? search, CancellationToken cancellationToken)
    {
        var query = _db.GovernmentSchemes.AsNoTracking().Where(x => x.IsActive);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.Name.Contains(term) || x.Category.Contains(term));
        }
        var items = await query.OrderBy(x => x.Name)
            .Select(x => new
            {
                x.Id,
                x.Name,
                x.Category,
                x.EligibilitySummary,
                x.OfficialUrl,
                x.LastVerifiedAt
            })
            .ToListAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Government schemes retrieved", items, Array.Empty<string>()));
    }

    [HttpGet("local-services")]
    public async Task<IActionResult> LocalServices(
        [FromQuery] string? search, [FromQuery] string? pinCode, CancellationToken cancellationToken)
    {
        var query = _db.LocalServices.AsNoTracking()
            .Include(x => x.Provider).ThenInclude(x => x.Village)
            .Where(x => x.IsActive && x.Provider.IsActive && x.Provider.User.IsActive);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.Category.Contains(term) || x.Title.Contains(term));
        }
        if (!string.IsNullOrWhiteSpace(pinCode))
            query = query.Where(x => x.PinCode == pinCode.Trim());

        var items = await query.OrderBy(x => x.Title).Take(100)
            .Select(x => new
            {
                x.Id,
                x.Category,
                x.Title,
                x.Description,
                x.PinCode,
                ProviderName = x.Provider.Name,
                ProviderPhone = x.Provider.Phone,
                Village = x.Provider.Village.Name,
                RatingCount = _db.Reviews.Count(review => review.LocalServiceId == x.Id && review.IsActive),
                AverageRating = _db.Reviews.Where(review => review.LocalServiceId == x.Id && review.IsActive)
                    .Select(review => (double?)review.Rating).Average()
            })
            .ToListAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Local services retrieved", new { items }, Array.Empty<string>()));
    }

    [Authorize]
    [HttpPost("local-services/{id:guid}/reviews")]
    public async Task<IActionResult> SaveReview(
        Guid id, [FromBody] ReviewRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        if (request.Rating is < 1 or > 5 || (request.Comment?.Length ?? 0) > 500)
            return BadRequest(new ApiResponse<object>(false, "Validation failed", null,
                new[] { "Rating must be 1–5 and comments must be 500 characters or fewer" }));
        var serviceExists = await _db.LocalServices.AnyAsync(
            x => x.Id == id && x.IsActive, cancellationToken);
        if (!serviceExists) return NotFound();

        var review = await _db.Reviews.FirstOrDefaultAsync(
            x => x.LocalServiceId == id && x.UserId == userId && x.IsActive, cancellationToken);
        if (review is null)
        {
            review = new Review { LocalServiceId = id, UserId = userId };
            _db.Reviews.Add(review);
        }
        review.Rating = request.Rating;
        review.Comment = string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment.Trim();
        review.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Review saved",
            new { review.Id, review.LocalServiceId, review.Rating, review.Comment }, Array.Empty<string>()));
    }

    [Authorize]
    [HttpPost("ai/assist")]
    public IActionResult Assist([FromBody] string prompt)
    {
        var safeResponse = "यह mock सहायक जवाब है। Live AI सेवा credentials उपलब्ध होने पर backend के माध्यम से जुड़ाई जाएगी। कृपया अंतिम निर्णय के लिए आधिकारिक स्रोत या स्थानीय विशेषज्ञ से पुष्टि करें.";
        return Ok(new ApiResponse<object>(true, "Mock assistant response",
            new { prompt, response = safeResponse, isMock = true }, Array.Empty<string>()));
    }

    public sealed record ReviewRequest(int Rating, string? Comment);

    private bool TryGetUserId(out Guid userId)
    {
        var subject = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ??
            User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(subject, out userId);
    }
}
