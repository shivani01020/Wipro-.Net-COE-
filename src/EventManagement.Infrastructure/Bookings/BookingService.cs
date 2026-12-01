using EventManagement.Application.Bookings;
using EventManagement.Domain.Entities;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using EventManagement.Application.Notifications;

namespace EventManagement.Infrastructure.Bookings;

public class BookingService : IBookingService
{
    private readonly EventManagementDbContext _context;

    private readonly INotificationService _notificationService;

public BookingService(
    EventManagementDbContext context,
    INotificationService notificationService)
{
    _context = context;
    _notificationService = notificationService;
}
    public async Task<object> CreateBookingAsync(int eventId, int userId)
    {
        var eventEntity = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == eventId);

        if (eventEntity == null)
        {
            throw new InvalidOperationException("Event not found.");
        }

        if (!eventEntity.IsPublished)
        {
            throw new InvalidOperationException("Event is not published.");
        }

        var existingBooking = await _context.Bookings
            .FirstOrDefaultAsync(b =>
                b.EventId == eventId &&
                b.UserId == userId &&
                b.Status != "Cancelled");

        if (existingBooking != null)
        {
            throw new InvalidOperationException(
                "You already have an active booking for this event.");
        }

        var confirmedBookings = await _context.Bookings
            .CountAsync(b =>
                b.EventId == eventId &&
                b.Status == "Confirmed");

        var status = confirmedBookings < eventEntity.Capacity
            ? "Confirmed"
            : "Waitlisted";

        var booking = new Booking
        {
            EventId = eventId,
            UserId = userId,
            Status = status
        };

        _context.Bookings.Add(booking);
await _context.SaveChangesAsync();

var notificationMessage = status == "Confirmed"
    ? $"Your booking for '{eventEntity.Title}' is confirmed."
    : $"'{eventEntity.Title}' is full. You have been added to the waitlist.";

await _notificationService.CreateAsync(
    userId,
    notificationMessage,
    status == "Confirmed" ? "BookingConfirmation" : "Waitlist");

return new
        {
            booking.Id,
            booking.EventId,
            booking.UserId,
            booking.BookingDate,
            booking.Status
        };
    }

    public async Task<bool> CancelBookingAsync(int bookingId, int userId)
{
    var booking = await _context.Bookings
        .FirstOrDefaultAsync(b =>
            b.Id == bookingId &&
            b.UserId == userId);

    if (booking == null)
    {
        return false;
    }

    if (booking.Status == "Cancelled")
    {
        return false;
    }

    var wasConfirmed = booking.Status == "Confirmed";

    booking.Status = "Cancelled";

    if (wasConfirmed)
    {
        var nextWaitlistedBooking = await _context.Bookings
            .Where(b =>
                b.EventId == booking.EventId &&
                b.Status == "Waitlisted")
            .OrderBy(b => b.BookingDate)
            .FirstOrDefaultAsync();

       if (nextWaitlistedBooking != null)
{
    nextWaitlistedBooking.Status = "Confirmed";

    await _notificationService.CreateAsync(
        nextWaitlistedBooking.UserId,
        $"A seat is now available for event #{nextWaitlistedBooking.EventId}. Your waitlisted booking has been confirmed.",
        "WaitlistPromotion");
}
    }

    await _context.SaveChangesAsync();

var eventEntity = await _context.Events
    .FirstOrDefaultAsync(e => e.Id == booking.EventId);

if (eventEntity != null)
{
    await _notificationService.CreateAsync(
        userId,
        $"Your booking for '{eventEntity.Title}' has been cancelled.",
        "Cancellation");
}

return true;
}

    public async Task<List<object>> GetUserBookingsAsync(int userId)
    {
        return await _context.Bookings
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.BookingDate)
            .Select(b => new
            {
                b.Id,
                b.EventId,
                EventTitle = b.Event!.Title,
                b.BookingDate,
                b.Status
            })
            .Cast<object>()
            .ToListAsync();
    }

    public async Task<List<object>> GetEventBookingsAsync(int eventId)
{
    return await _context.Bookings
        .Where(b => b.EventId == eventId)
        .Include(b => b.User)
        .Select(b => new
        {
            b.Id,
            b.EventId,
            b.UserId,
            UserName = b.User!.FullName,
            UserEmail = b.User.Email,
            b.Status,
            b.BookingDate,
            b.IsAttended
        })
        .Cast<object>()
        .ToListAsync();
}

public async Task<bool> MarkAttendanceAsync(int bookingId)
{
    var booking = await _context.Bookings
        .FirstOrDefaultAsync(b => b.Id == bookingId);

    if (booking == null)
        return false;

    if (booking.Status != "Confirmed")
        return false;

    booking.IsAttended = true;

    await _context.SaveChangesAsync();

    return true;
}
}