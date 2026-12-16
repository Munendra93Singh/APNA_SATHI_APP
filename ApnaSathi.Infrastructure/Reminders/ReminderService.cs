using ApnaSathi.Application.Reminders;
using ApnaSathi.Domain;
using Microsoft.EntityFrameworkCore;

namespace ApnaSathi.Infrastructure.Reminders;

public sealed class ReminderService : IReminderService
{
    private readonly ApnaSathiDbContext _db;

    public ReminderService(ApnaSathiDbContext db) => _db = db;

    public async Task<IReadOnlyList<LifeReminder>> GetPendingAsync(
        Guid ownerUserId, CancellationToken cancellationToken) =>
        await _db.LifeReminders.AsNoTracking()
            .Where(x => x.UserId == ownerUserId && x.IsActive &&
                (x.Status == "Pending" || x.Status == "Notified"))
            .OrderBy(x => x.RemindAt)
            .ToListAsync(cancellationToken);

    public async Task<LifeReminder> CreateAsync(
        Guid ownerUserId, string title, string? description, DateTimeOffset remindAt,
        CancellationToken cancellationToken)
    {
        var reminder = new LifeReminder
        {
            UserId = ownerUserId,
            Title = title.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            RemindAt = remindAt.UtcDateTime,
            Status = "Pending"
        };
        _db.LifeReminders.Add(reminder);
        await _db.SaveChangesAsync(cancellationToken);
        return reminder;
    }

    public async Task<LifeReminder?> SetStatusAsync(
        Guid ownerUserId, Guid reminderId, string status, CancellationToken cancellationToken)
    {
        var reminder = await _db.LifeReminders.FirstOrDefaultAsync(
            x => x.Id == reminderId && x.UserId == ownerUserId && x.IsActive, cancellationToken);
        if (reminder is null) return null;
        if (reminder.Status is "Completed" or "Cancelled") return null;
        reminder.Status = status;
        reminder.IsDismissed = status == "Cancelled";
        reminder.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return reminder;
    }
}
