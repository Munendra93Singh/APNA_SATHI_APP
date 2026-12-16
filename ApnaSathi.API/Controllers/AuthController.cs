using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ApnaSathi.API.Models;
using ApnaSathi.API.Services;
using ApnaSathi.Domain;
using ApnaSathi.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace ApnaSathi.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly ApnaSathiDbContext _db;
    private readonly IConfiguration _config;
    public AuthController(ApnaSathiDbContext db, IConfiguration config) { _db = db; _config = config; }

    public sealed record RegisterRequest(string FullName,string MobileNumber,string? Email,string Password,string Village,string District,string State,string UserType);
    public sealed record LoginRequest(string MobileNumber,string Password);
    public sealed record AuthenticatedProfile(
        string FullName, string MobileNumber, string? Email,
        string Village, string District, string State, string UserType);

    [HttpPost("register")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<ApiResponse<object>>> Register(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) || request.FullName.Trim().Length > 120 ||
            request.MobileNumber.Length != 10 || request.MobileNumber[0] is < '6' or > '9' ||
            !request.MobileNumber.All(char.IsDigit) || request.Password.Length < 8 || request.Password.Length > 128 ||
            (request.Email is not null && (request.Email.Length > 254 || !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(request.Email))) ||
            string.IsNullOrWhiteSpace(request.Village) || string.IsNullOrWhiteSpace(request.District) ||
            request.Village.Trim().Length > 100 || request.District.Trim().Length > 100 ||
            string.IsNullOrWhiteSpace(request.State) || request.State.Trim().Length > 100 ||
            !RegistrationRolePolicy.IsAllowedUserType(request.UserType))
            return BadRequest(new ApiResponse<object>(false, "Validation failed", null, new[] { "Check required fields, mobile number, password, and user type" }));
        if (await _db.Users.AnyAsync(x => x.MobileNumber == request.MobileNumber))
            return Conflict(new ApiResponse<object>(false, "Mobile number already registered", null, new[] { "Duplicate user" }));

        await using var transaction = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var village = await LocationResolver.ResolveAsync(_db, request.Village.Trim(), request.District.Trim(), request.State.Trim());
        var role = await _db.Roles.FirstOrDefaultAsync(x => x.Name == request.UserType);
        if (role is null)
        {
            role = new Role { Name = request.UserType };
            _db.Roles.Add(role);
        }
        var user = new User { FullName = request.FullName.Trim(), MobileNumber = request.MobileNumber, Email = request.Email,
            PasswordHash = HashPassword(request.Password), VillageId = village.Id,
            Profile = new UserProfile { UserType = request.UserType, Phone = request.MobileNumber } };
        user.UserRoles.Add(new UserRole { User = user, Role = role });
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
        return Ok(new ApiResponse<object>(true, "Registration successful", new { user.Id, user.FullName }, Array.Empty<string>()));
    }

    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<ApiResponse<object>>> Login(LoginRequest request)
    {
        var user = await _db.Users
            .Include(x => x.UserRoles).ThenInclude(x => x.Role)
            .Include(x => x.Profile)
            .Include(x => x.Village).ThenInclude(x => x!.District).ThenInclude(x => x.State)
            .FirstOrDefaultAsync(x => x.MobileNumber == request.MobileNumber);
        if (user is null || !user.IsActive || !VerifyPassword(request.Password, user.PasswordHash))
            return Unauthorized(new ApiResponse<object>(false, "Invalid credentials", null, new[] { "Invalid mobile number or password" }));
        var accessToken = CreateAccessToken(user);
        var refreshToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        var refreshHash = HashRefreshToken(refreshToken);
        _db.RefreshTokens.Add(new RefreshToken { UserId = user.Id, TokenHash = refreshHash, ExpiresAt = DateTime.UtcNow.AddDays(7) });
        await _db.SaveChangesAsync();
        Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
        {
            HttpOnly = true, Secure = Request.IsHttps, SameSite = SameSiteMode.Strict, Expires = DateTimeOffset.UtcNow.AddDays(7), Path = "/api/v1/auth"
        });
        var profile = new AuthenticatedProfile(
            user.FullName, user.MobileNumber, user.Email,
            user.Village?.Name ?? "", user.Village?.District.Name ?? "",
            user.Village?.District.State.Name ?? "", user.Profile?.UserType ?? "");
        return Ok(new ApiResponse<object>(true, "Login successful",
            new { accessToken, expiresIn = 900, fullName = user.FullName, profile },
            Array.Empty<string>()));
    }

    [HttpPost("refresh")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<ApiResponse<object>>> Refresh()
    {
        if (!Request.Cookies.TryGetValue("refreshToken", out var presented))
            return Unauthorized(new ApiResponse<object>(false, "Refresh token missing", null, new[] { "Missing refresh cookie" }));
        var presentedHash = HashRefreshToken(presented);
        var oldToken = await _db.RefreshTokens.Include(x => x.User).ThenInclude(x => x.UserRoles).ThenInclude(x => x.Role)
            .FirstOrDefaultAsync(x => x.TokenHash == presentedHash && x.RevokedAt == null && x.ExpiresAt > DateTime.UtcNow);
        if (oldToken is null)
            return Unauthorized(new ApiResponse<object>(false, "Refresh token invalid", null, new[] { "Invalid or expired refresh token" }));
        if (!oldToken.User.IsActive)
        {
            oldToken.RevokedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            Response.Cookies.Delete("refreshToken", new CookieOptions
            {
                HttpOnly = true, Secure = Request.IsHttps, SameSite = SameSiteMode.Strict, Path = "/api/v1/auth"
            });
            return Unauthorized(new ApiResponse<object>(false, "Account unavailable", null, new[] { "Invalid or expired refresh token" }));
        }

        oldToken.RevokedAt = DateTime.UtcNow;
        var newToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        var newHash = HashRefreshToken(newToken);
        oldToken.ReplacedByTokenHash = newHash;
        _db.RefreshTokens.Add(new RefreshToken { UserId = oldToken.UserId, TokenHash = newHash, ExpiresAt = DateTime.UtcNow.AddDays(7) });
        await _db.SaveChangesAsync();
        Response.Cookies.Append("refreshToken", newToken, new CookieOptions
        {
            HttpOnly = true, Secure = Request.IsHttps, SameSite = SameSiteMode.Strict, Expires = DateTimeOffset.UtcNow.AddDays(7), Path = "/api/v1/auth"
        });
        var accessToken = CreateAccessToken(oldToken.User);
        return Ok(new ApiResponse<object>(true, "Token refreshed", new { accessToken, expiresIn = 900 }, Array.Empty<string>()));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        if (Request.Cookies.TryGetValue("refreshToken", out var token))
        {
            var hash = HashRefreshToken(token);
            var refresh = await _db.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == hash);
            if (refresh is not null) refresh.RevokedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
        Response.Cookies.Delete("refreshToken", new CookieOptions { HttpOnly = true, Secure = Request.IsHttps, SameSite = SameSiteMode.Strict, Path = "/api/v1/auth" });
        return Ok(new ApiResponse<object>(true, "Logged out", null, Array.Empty<string>()));
    }

    private string CreateAccessToken(User user)
    {
        var claims = new List<Claim> { new(JwtRegisteredClaimNames.Sub, user.Id.ToString()), new(ClaimTypes.Name, user.FullName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) };
        claims.AddRange(user.UserRoles.Select(x => new Claim(ClaimTypes.Role, x.Role.Name)));
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(_config["Jwt:Issuer"], _config["Jwt:Audience"], claims,
            expires: DateTime.UtcNow.AddMinutes(int.TryParse(_config["Jwt:AccessMinutes"], out var m) ? m : 15), signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    private static string HashPassword(string password)
    {
        using var derive = new Rfc2898DeriveBytes(password, 16, 100_000, HashAlgorithmName.SHA256);
        return Convert.ToHexString(derive.Salt) + ":" + Convert.ToHexString(derive.GetBytes(32));
    }
    private static bool VerifyPassword(string password, string stored)
    {
        var parts = stored.Split(':'); if (parts.Length != 2) return false;
        var salt = Convert.FromHexString(parts[0]); var expected = Convert.FromHexString(parts[1]);
        using var derive = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
        return CryptographicOperations.FixedTimeEquals(expected, derive.GetBytes(32));
    }
    private static string HashRefreshToken(string token) { using var sha = SHA256.Create(); return Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(token))); }
}
