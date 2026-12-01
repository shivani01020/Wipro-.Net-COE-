namespace EventManagement.Application.Bookings;

public interface IBookingService
{
    Task<object> CreateBookingAsync(int eventId, int userId);
    Task<bool> CancelBookingAsync(int bookingId, int userId);
    Task<List<object>> GetUserBookingsAsync(int userId);
    Task<List<object>> GetEventBookingsAsync(int eventId);
    Task<bool> MarkAttendanceAsync(int bookingId);
}