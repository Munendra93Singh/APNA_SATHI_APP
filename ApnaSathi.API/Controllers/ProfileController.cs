using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ApnaSathi.API.Models;
using ApnaSathi.API.Services;
using ApnaSathi.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApnaSathi.API.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
public sealed class ProfileController : ControllerBase
{
    private readonly ApnaSathiDbContext _db;
    public ProfileController(ApnaSathiDbContext db) => _db = db;

    public sealed record ProfileResponse(
        string FullName, string MobileNumber, string? Email,
        string Village, string District, string State, string UserType);
    public sealed record UpdateProfileRequest(
        string FullName, string? Email, string Village, string District, string State);

    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<ProfileResponse>>> GetMyProfile()
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var user = await _db.Users.AsNoTracking()
            .Include(x => x.Profile)
            .Include(x => x.Village).ThenInclude(x => x!.District).ThenInclude(x => x.State)
            .FirstOrDefaultAsync(x => x.Id == userId);
        if (user is null) return NotFound();

        var profile = new ProfileResponse(
            user.FullName, user.MobileNumber, user.Email,
            user.Village?.Name ?? "", user.Village?.District.Name ?? "",
            user.Village?.District.State.Name ?? "", user.Profile?.UserType ?? "");
        return Ok(new ApiResponse<ProfileResponse>(true, "Profile retrieved", profile, Array.Empty<string>()));
    }

    [HttpPut("me")]
    public async Task<ActionResult<ApiResponse<ProfileResponse>>> UpdateMyProfile(UpdateProfileRequest request)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        if (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Village) ||
            string.IsNullOrWhiteSpace(request.District) || string.IsNullOrWhiteSpace(request.State) ||
            (request.Email is not null && !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(request.Email)))
            return BadRequest(new ApiResponse<ProfileResponse>(false, "Validation failed", null,
                new[] { "Name and location are required; email must be valid" }));

        var user = await _db.Users.Include(x => x.Profile).FirstOrDefaultAsync(x => x.Id == userId);
        if (user is null) return NotFound();
        await using var transaction = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var village = await LocationResolver.ResolveAsync(_db, request.Village.Trim(), request.District.Trim(), request.State.Trim());
        user.FullName = request.FullName.Trim();
        user.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim();
        user.VillageId = village.Id;
        user.UpdatedAt = DateTime.UtcNow;
        if (user.Profile is not null) user.Profile.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        var response = new ProfileResponse(user.FullName, user.MobileNumber, user.Email,
            village.Name, request.District.Trim(), request.State.Trim(), user.Profile?.UserType ?? "");
        return Ok(new ApiResponse<ProfileResponse>(true, "Profile updated", response, Array.Empty<string>()));
    }

    private bool TryGetUserId(out Guid userId)
    {
        var subject = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(subject, out userId);
    }
}
