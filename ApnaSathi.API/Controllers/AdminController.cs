using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ApnaSathi.API.Models;
using ApnaSathi.Domain;
using ApnaSathi.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace ApnaSathi.API.Controllers;

[ApiController]
[Authorize(Policy = "AdminOnly")]
[EnableRateLimiting("admin")]
[Route("api/admin")]
public sealed class AdminController : ControllerBase
{
    private readonly ApnaSathiDbContext _db;

    public AdminController(ApnaSathiDbContext db) => _db = db;

    public sealed record UserStatusRequest(bool IsActive);
    public sealed record AssignRoleRequest(string RoleName);

    [HttpGet("session")]
    public IActionResult Session() => Ok(new ApiResponse<object>(
        true, "Administrator access verified", new { IsAdmin = true }, Array.Empty<string>()));

    [HttpGet("dashboard")]
    public async Task<ActionResult<ApiResponse<object>>> Dashboard(CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var newRegistrationStart = now.AddDays(-7);
        var activeUsers = _db.Users.AsNoTracking().Where(x => x.IsActive);
        var pendingJobs = _db.Jobs.AsNoTracking().Where(x => x.IsActive && !x.IsVerified);

        var data = new
        {
            TotalRegisteredUsers = await _db.Users.CountAsync(cancellationToken),
            ActiveUsers = await activeUsers.CountAsync(cancellationToken),
            SuspendedUsers = await _db.Users.CountAsync(x => !x.IsActive, cancellationToken),
            NewRegistrationsLast7Days = await _db.Users.CountAsync(x => x.CreatedAt >= newRegistrationStart, cancellationToken),
            TotalVoiceInteractions = await _db.AIConversations.CountAsync(cancellationToken),
            PendingUnverifiedJobs = await pendingJobs.CountAsync(cancellationToken),
            DatabaseHealthy = await _db.Database.CanConnectAsync(cancellationToken),
            EstimatedAiApiCost = (decimal?)null,
            AiCostTrackingEnabled = false,
            RecentAdministrativeActivities = await _db.AuditLogs.AsNoTracking()
                .Where(x => x.Action.StartsWith("Admin."))
                .OrderByDescending(x => x.CreatedAt)
                .Take(10)
                .Select(x => new { x.Action, x.EntityName, x.EntityId, x.ActorUserId, x.CreatedAt })
                .ToListAsync(cancellationToken)
        };

        return Ok(new ApiResponse<object>(true, "Administrator dashboard retrieved", data, Array.Empty<string>()));
    }

    [HttpGet("users")]
    public async Task<ActionResult<ApiResponse<object>>> Users(
        [FromQuery] string? search,
        [FromQuery] string status = "all",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        if (page < 1 || pageSize is < 1 or > 100 || (search?.Length ?? 0) > 120 ||
            status is not ("all" or "active" or "suspended"))
            return BadRequest(new ApiResponse<object>(false, "Invalid user query", null,
                new[] { "Use a valid status, search term, page and page size (1-100)" }));

        var query = _db.Users.AsNoTracking().AsQueryable();
        if (status == "active") query = query.Where(x => x.IsActive);
        if (status == "suspended") query = query.Where(x => !x.IsActive);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.FullName.Contains(term) || x.MobileNumber.Contains(term) ||
                                     (x.Email != null && x.Email.Contains(term)));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var users = await query.OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new
            {
                x.Id,
                x.FullName,
                x.MobileNumber,
                x.Email,
                x.IsActive,
                x.CreatedAt,
                Roles = x.UserRoles.Select(userRole => userRole.Role.Name).ToArray()
            })
            .ToListAsync(cancellationToken);

        return Ok(new ApiResponse<object>(true, "Users retrieved",
            new { Items = users, TotalCount = totalCount, Page = page, PageSize = pageSize }, Array.Empty<string>()));
    }

    [HttpPatch("users/{id:guid}/status")]
    public async Task<IActionResult> UpdateUserStatus(
        Guid id, UserStatusRequest request, CancellationToken cancellationToken)
    {
        var user = await _db.Users.Include(x => x.UserRoles).ThenInclude(x => x.Role)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (user is null) return NotFound();
        if (user.IsActive == request.IsActive)
            return Ok(new ApiResponse<object>(true, "User status is unchanged",
                new { user.Id, user.IsActive }, Array.Empty<string>()));

        var isAdmin = user.UserRoles.Any(x => x.Role.Name == "Admin");
        if (isAdmin && !request.IsActive &&
            await _db.UserRoles.CountAsync(x => x.Role.Name == "Admin" && x.User.IsActive, cancellationToken) <= 1)
            return Conflict(new ApiResponse<object>(false, "Cannot suspend final administrator", null,
                new[] { "Assign another administrator before suspending this account" }));

        user.IsActive = request.IsActive;
        user.UpdatedAt = DateTime.UtcNow;
        if (!request.IsActive)
        {
            var activeTokens = await _db.RefreshTokens
                .Where(x => x.UserId == id && x.RevokedAt == null)
                .ToListAsync(cancellationToken);
            foreach (var token in activeTokens) token.RevokedAt = DateTime.UtcNow;
        }

        WriteAuditLog(request.IsActive ? "Admin.UserActivated" : "Admin.UserSuspended", "User", id.ToString());
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "User status updated", new { user.Id, user.IsActive }, Array.Empty<string>()));
    }

    [HttpGet("roles")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<string>>>> Roles(CancellationToken cancellationToken)
    {
        var roles = await _db.Roles.AsNoTracking().Where(x => x.IsActive)
            .OrderBy(x => x.Name).Select(x => x.Name).ToListAsync(cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<string>>(true, "Roles retrieved", roles, Array.Empty<string>()));
    }

    [HttpPost("users/{id:guid}/roles")]
    public async Task<IActionResult> AssignRole(
        Guid id, AssignRoleRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RoleName) || request.RoleName.Trim().Length > 32)
            return BadRequest(new ApiResponse<object>(false, "Invalid role", null, new[] { "Provide a valid role name" }));

        var user = await _db.Users.Include(x => x.UserRoles).ThenInclude(x => x.Role)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        var role = await _db.Roles.FirstOrDefaultAsync(
            x => x.Name == request.RoleName.Trim() && x.IsActive, cancellationToken);
        if (user is null || role is null) return NotFound();
        if (user.UserRoles.Any(x => x.RoleId == role.Id))
            return Conflict(new ApiResponse<object>(false, "Role already assigned", null, Array.Empty<string>()));

        _db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id });
        WriteAuditLog("Admin.RoleAssigned", "User", id.ToString(), role.Name);
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Role assigned", new { user.Id, role.Name }, Array.Empty<string>()));
    }

    [HttpDelete("users/{id:guid}/roles/{roleName}")]
    public async Task<IActionResult> RevokeRole(
        Guid id, string roleName, CancellationToken cancellationToken)
    {
        var userRole = await _db.UserRoles.Include(x => x.Role)
            .FirstOrDefaultAsync(x => x.UserId == id && x.Role.Name == roleName, cancellationToken);
        if (userRole is null) return NotFound();

        if (userRole.Role.Name == "Admin" &&
            await _db.UserRoles.CountAsync(x => x.Role.Name == "Admin" && x.User.IsActive, cancellationToken) <= 1)
            return Conflict(new ApiResponse<object>(false, "Cannot revoke final administrator", null,
                new[] { "Assign another administrator before revoking this role" }));

        _db.UserRoles.Remove(userRole);
        WriteAuditLog("Admin.RoleRevoked", "User", id.ToString(), userRole.Role.Name);
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Role revoked", null, Array.Empty<string>()));
    }

    [HttpGet("audit-logs")]
    public async Task<ActionResult<ApiResponse<object>>> AuditLogs(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        if (page < 1 || pageSize is < 1 or > 100)
            return BadRequest(new ApiResponse<object>(false, "Invalid audit query", null,
                new[] { "Page size must be between 1 and 100" }));

        var logs = await _db.AuditLogs.AsNoTracking()
            .Where(x => x.Action.StartsWith("Admin."))
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new { x.Id, x.ActorUserId, x.Action, x.EntityName, x.EntityId, x.CreatedAt })
            .ToListAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Administrative audit logs retrieved", logs, Array.Empty<string>()));
    }

    private void WriteAuditLog(string action, string entityName, string entityId, string? details = null)
    {
        var subject = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ??
                      User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(subject, out var actorUserId))
            throw new InvalidOperationException("The authenticated administrator token has no valid user identifier.");

        _db.AuditLogs.Add(new AuditLog
        {
            ActorUserId = actorUserId,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            Details = details
        });
    }
}
