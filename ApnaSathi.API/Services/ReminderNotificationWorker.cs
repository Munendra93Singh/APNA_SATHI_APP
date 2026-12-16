using ApnaSathi.Domain;
using ApnaSathi.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace ApnaSathi.API.Services;

public sealed class ReminderNotificationWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ReminderNotificationWorker> _logger;

    public ReminderNotificationWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<ReminderNotificationWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await DispatchDueRemindersAsync(stoppingToken);
            }
            catch (SqlException error)
            {
                _logger.LogError(error, "Reminder dispatch could not reach SQL Server");
            }
            catch (DbUpdateException error)
            {
                _logger.LogError(error, "Reminder notification could not be persisted");
            }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }

    private async Task DispatchDueRemindersAsync(CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApnaSathiDbContext>();
        var now = DateTime.UtcNow;
        var dueReminders = await db.LifeReminders
            .Where(x => x.IsActive && x.Status == "Pending" && x.RemindAt <= now)
            .OrderBy(x => x.RemindAt)
            .Take(50)
            .ToListAsync(cancellationToken);

        foreach (var reminder in dueReminders)
        {
            reminder.Status = "Notified";
            reminder.UpdatedAt = now;
            db.Notifications.Add(new Notification
            {
                UserId = reminder.UserId,
                Title = reminder.Title,
                Message = reminder.Description ?? "Your saved reminder is due.",
                SourceReminderId = reminder.Id
            });
        }

        if (dueReminders.Count > 0)
            await db.SaveChangesAsync(cancellationToken);
    }
}
