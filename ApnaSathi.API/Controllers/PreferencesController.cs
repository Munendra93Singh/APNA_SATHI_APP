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
public sealed class PreferencesController : ControllerBase
{
    private static readonly HashSet<string> SupportedRoles = new(StringComparer.Ordinal)
    {
        "farmer", "worker", "student", "homemaker", "professional", "shopkeeper", "senior-citizen", "other"
    };

    private readonly ApnaSathiDbContext _db;
    public PreferencesController(ApnaSathiDbContext db) => _db = db;

    public sealed record PreferencesResponse(
        string PreferredLanguage, bool PersonalizationEnabled, bool OnboardingCompleted, IReadOnlyList<string> SelectedRoles);
    public sealed record UpdatePreferencesRequest(
        string PreferredLanguage, bool PersonalizationEnabled, IReadOnlyList<string>? SelectedRoles);

    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<PreferencesResponse>>> GetMine()
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var preferences = await _db.UserPreferences.Include(x => x.SelectedRoles)
            .FirstOrDefaultAsync(x => x.UserId == userId);
        return Ok(new ApiResponse<PreferencesResponse>(true, "Preferences retrieved",
            ToResponse(preferences), Array.Empty<string>()));
    }

    [HttpPut("me")]
    public async Task<ActionResult<ApiResponse<PreferencesResponse>>> SaveMine(UpdatePreferencesRequest request)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var language = request.PreferredLanguage?.Trim().ToLowerInvariant();
        if (language is not ("hi" or "en"))
            return BadRequest(new ApiResponse<PreferencesResponse>(false, "Validation failed", null,
                new[] { "Preferred language must be hi or en" }));

        var roles = request.SelectedRoles ?? Array.Empty<string>();
        var normalizedRoles = roles.Select(x => x?.Trim().ToLowerInvariant() ?? "")
            .Where(x => x.Length > 0).Distinct(StringComparer.Ordinal).ToArray();
        if (normalizedRoles.Length != roles.Count || normalizedRoles.Any(x => !SupportedRoles.Contains(x)))
            return BadRequest(new ApiResponse<PreferencesResponse>(false, "Validation failed", null,
                new[] { "One or more selected interests are not supported" }));
        if (request.PersonalizationEnabled && normalizedRoles.Length == 0)
            return BadRequest(new ApiResponse<PreferencesResponse>(false, "Validation failed", null,
                new[] { "Select at least one interest to enable personalization" }));

        var preferences = await _db.UserPreferences.Include(x => x.SelectedRoles)
            .FirstOrDefaultAsync(x => x.UserId == userId);
        if (preferences is null)
        {
            preferences = new UserPreferences { UserId = userId };
            _db.UserPreferences.Add(preferences);
        }

        preferences.PreferredLanguage = language;
        preferences.PersonalizationEnabled = request.PersonalizationEnabled;
        preferences.OnboardingCompleted = true;
        preferences.UpdatedAt = DateTime.UtcNow;
        var savedRoles = preferences.SelectedRoles.Select(x => x.RoleCode).ToHashSet(StringComparer.Ordinal);
        var requestedRoles = request.PersonalizationEnabled
            ? normalizedRoles.ToHashSet(StringComparer.Ordinal)
            : new HashSet<string>(StringComparer.Ordinal);
        foreach (var role in preferences.SelectedRoles.Where(x => !requestedRoles.Contains(x.RoleCode)).ToArray())
            preferences.SelectedRoles.Remove(role);
        foreach (var role in requestedRoles.Where(x => !savedRoles.Contains(x)))
            preferences.SelectedRoles.Add(new UserPreferenceRole { Preferences = preferences, RoleCode = role });

        await _db.SaveChangesAsync();
        return Ok(new ApiResponse<PreferencesResponse>(true, "Preferences saved",
            ToResponse(preferences), Array.Empty<string>()));
    }

    private static PreferencesResponse ToResponse(UserPreferences? preferences) =>
        new(preferences?.PreferredLanguage ?? "hi",
            preferences?.PersonalizationEnabled ?? false,
            preferences?.OnboardingCompleted ?? false,
            preferences?.SelectedRoles.Select(x => x.RoleCode).OrderBy(x => x).ToArray() ?? Array.Empty<string>());

    private bool TryGetUserId(out Guid userId)
    {
        var subject = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(subject, out userId);
    }
}
