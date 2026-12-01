namespace EventManagement.Application.Notifications;

public interface INotificationService
{
    Task CreateAsync(int userId, string message, string type);
    Task<List<object>> GetUserNotificationsAsync(int userId);
    Task<bool> MarkAsReadAsync(int notificationId, int userId);
    Task CreateUpcomingEventRemindersAsync(int userId);
}