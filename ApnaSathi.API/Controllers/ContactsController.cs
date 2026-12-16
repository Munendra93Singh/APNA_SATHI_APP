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
[Route("api/v1/contacts")]
public sealed class ContactsController : ControllerBase
{
    private readonly ApnaSathiDbContext _db;
    public ContactsController(ApnaSathiDbContext db) => _db = db;

    public sealed record ContactRequest(
        string FullName, string? MobileNumber, string? Email, string? Relationship, string? Notes);
    public sealed record ContactResponse(
        Guid Id, string FullName, string MobileNumber, string? Email, string? Relationship, string? Notes);

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ContactResponse>>>> Get(
        [FromQuery] string? search, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var query = _db.Contacts.AsNoTracking().Where(x => x.UserId == userId && x.IsActive);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.FullName.Contains(term) || x.MobileNumber.Contains(term) ||
                (x.Email != null && x.Email.Contains(term)));
        }

        var contacts = await query.OrderBy(x => x.FullName)
            .Select(x => new ContactResponse(x.Id, x.FullName, x.MobileNumber,
                x.Email, x.Relationship, x.Notes))
            .ToListAsync(cancellationToken);
        return Ok(new ApiResponse<IReadOnlyList<ContactResponse>>(
            true, "Contacts retrieved", contacts, Array.Empty<string>()));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ContactResponse>>> Create(
        ContactRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        if (!IsValid(request))
            return BadRequest(new ApiResponse<ContactResponse>(false, "Validation failed", null,
                new[] { "Provide a name and a valid phone number or email address" }));

        var contact = new Contact
        {
            UserId = userId,
            FullName = request.FullName.Trim(),
            MobileNumber = request.MobileNumber?.Trim() ?? "",
            Email = Normalize(request.Email),
            Relationship = Normalize(request.Relationship),
            Notes = Normalize(request.Notes)
        };
        _db.Contacts.Add(contact);
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<ContactResponse>(true, "Contact saved", ToResponse(contact), Array.Empty<string>()));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<ContactResponse>>> Update(
        Guid id, ContactRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        if (!IsValid(request))
            return BadRequest(new ApiResponse<ContactResponse>(false, "Validation failed", null,
                new[] { "Provide a name and a valid phone number or email address" }));

        var contact = await _db.Contacts.FirstOrDefaultAsync(
            x => x.Id == id && x.UserId == userId && x.IsActive, cancellationToken);
        if (contact is null) return NotFound();
        contact.FullName = request.FullName.Trim();
        contact.MobileNumber = request.MobileNumber?.Trim() ?? "";
        contact.Email = Normalize(request.Email);
        contact.Relationship = Normalize(request.Relationship);
        contact.Notes = Normalize(request.Notes);
        contact.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<ContactResponse>(true, "Contact updated", ToResponse(contact), Array.Empty<string>()));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var contact = await _db.Contacts.FirstOrDefaultAsync(
            x => x.Id == id && x.UserId == userId && x.IsActive, cancellationToken);
        if (contact is null) return NotFound();
        contact.IsActive = false;
        contact.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new ApiResponse<object>(true, "Contact deleted", null, Array.Empty<string>()));
    }

    private static bool IsValid(ContactRequest request)
    {
        var name = request.FullName?.Trim() ?? "";
        var phone = request.MobileNumber?.Trim() ?? "";
        var email = request.Email?.Trim();
        var phoneValid = string.IsNullOrEmpty(phone) ||
            (phone.Length is >= 7 and <= 20 && phone.Any(char.IsDigit) &&
             phone.All(character => char.IsDigit(character) || character is '+' or '-' or ' ' or '(' or ')'));
        var emailValid = string.IsNullOrEmpty(email) ||
            (email.Length <= 254 && new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email));
        return !string.IsNullOrWhiteSpace(name) && name.Length <= 120 &&
            (phone.Length > 0 || !string.IsNullOrEmpty(email)) && phoneValid && emailValid &&
            (request.Relationship?.Length ?? 0) <= 50 && (request.Notes?.Length ?? 0) <= 500;
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static ContactResponse ToResponse(Contact contact) =>
        new(contact.Id, contact.FullName, contact.MobileNumber, contact.Email,
            contact.Relationship, contact.Notes);

    private bool TryGetUserId(out Guid userId)
    {
        var subject = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ??
            User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(subject, out userId);
    }
}
