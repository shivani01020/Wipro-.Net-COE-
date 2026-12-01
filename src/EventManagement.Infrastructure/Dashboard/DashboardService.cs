using EventManagement.Application.Dashboard;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Dashboard;

public class DashboardService : IDashboardService
{
    private readonly EventManagementDbContext _context;

    public DashboardService(EventManagementDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummary> GetSummaryAsync()
    {
        return new DashboardSummary
        {
            TotalUsers = await _context.Users.CountAsync(),
            TotalEvents = await _context.Events.CountAsync(),
            PublishedEvents = await _context.Events
                .CountAsync(e => e.IsPublished),
            TotalBookings = await _context.Bookings.CountAsync(),
            ConfirmedBookings = await _context.Bookings
                .CountAsync(b => b.Status == "Confirmed"),
            WaitlistedBookings = await _context.Bookings
                .CountAsync(b => b.Status == "Waitlisted")
        };
    }
    public async Task<List<EventReport>> GetEventReportsAsync()
{
    var events = await _context.Events
        .OrderBy(e => e.StartDate)
        .ToListAsync();

    var reports = new List<EventReport>();

    foreach (var eventEntity in events)
    {
        var confirmed = await _context.Bookings
            .CountAsync(b =>
                b.EventId == eventEntity.Id &&
                b.Status == "Confirmed");

        var waitlisted = await _context.Bookings
            .CountAsync(b =>
                b.EventId == eventEntity.Id &&
                b.Status == "Waitlisted");

        var cancelled = await _context.Bookings
            .CountAsync(b =>
                b.EventId == eventEntity.Id &&
                b.Status == "Cancelled");

        reports.Add(new EventReport
        {
            EventId = eventEntity.Id,
            EventTitle = eventEntity.Title,
            Capacity = eventEntity.Capacity,
            ConfirmedBookings = confirmed,
            WaitlistedBookings = waitlisted,
            CancelledBookings = cancelled,
           AttendedBookings = await _context.Bookings
    .CountAsync(b =>
        b.EventId == eventEntity.Id &&
        b.IsAttended),
            AvailableSeats = Math.Max(eventEntity.Capacity - confirmed, 0)
        });
    }

    return reports;
}
}