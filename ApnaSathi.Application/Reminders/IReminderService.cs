using ApnaSathi.Domain;

namespace ApnaSathi.Application.Reminders;

public interface IReminderService
{
    Task<IReadOnlyList<LifeReminder>> GetPendingAsync(Guid ownerUserId, CancellationToken cancellationToken);
    Task<LifeReminder> CreateAsync(Guid ownerUserId, string title, string? description,
        DateTimeOffset remindAt, CancellationToken cancellationToken);
    Task<LifeReminder?> SetStatusAsync(Guid ownerUserId, Guid reminderId, string status,
        CancellationToken cancellationToken);
}
