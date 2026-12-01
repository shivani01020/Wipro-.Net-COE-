using EventManagement.Application.Notifications;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Notifications;

public class NotificationService : INotificationService
{
    private readonly EventManagementDbContext _context;

    public NotificationService(EventManagementDbContext context)
    {
        _context = context;
    }

    public async Task CreateAsync(
        int userId,
        string message,
        string type)
    {
        var notification = new EventManagement.Domain.Entities.Notification
        {
            UserId = userId,
            Message = message,
            Type = type
        };

        _context.Notifications.Add(notification);

        await _context.SaveChangesAsync();
    }

    public async Task<List<object>> GetUserNotificationsAsync(int userId)
    {
        return await _context.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new
            {
                n.Id,
                n.Message,
                n.Type,
                n.IsRead,
                n.CreatedAt
            })
            .Cast<object>()
            .ToListAsync();
    }

    public async Task<bool> MarkAsReadAsync(
        int notificationId,
        int userId)
    {
        var notification = await _context.Notifications
            .FirstOrDefaultAsync(n =>
                n.Id == notificationId &&
                n.UserId == userId);

        if (notification == null)
            return false;

        notification.IsRead = true;

        await _context.SaveChangesAsync();

        return true;
    }
    public async Task CreateUpcomingEventRemindersAsync(int userId)
{
    var now = DateTime.UtcNow;
    var reminderLimit = now.AddHours(24);

    var upcomingBookings = await _context.Bookings
        .Include(b => b.Event)
        .Where(b =>
            b.UserId == userId &&
            b.Status == "Confirmed" &&
            b.Event != null &&
            b.Event.StartDate > now &&
            b.Event.StartDate <= reminderLimit)
        .ToListAsync();

    foreach (var booking in upcomingBookings)
    {
        var alreadyExists = await _context.Notifications.AnyAsync(n =>
            n.UserId == userId &&
            n.Type == "EventReminder" &&
            n.Message.Contains(booking.Event!.Title));

        if (!alreadyExists)
        {
            await CreateAsync(
                userId,
                $"Reminder: '{booking.Event!.Title}' starts within 24 hours.",
                "EventReminder");
        }
    }
}
}