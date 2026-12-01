namespace EventManagement.Application.Dashboard;

public class EventReport
{
    public int EventId { get; set; }
    public string EventTitle { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int ConfirmedBookings { get; set; }
    public int WaitlistedBookings { get; set; }
    public int CancelledBookings { get; set; }
    public int AttendedBookings { get; set; }
    public int AvailableSeats { get; set; }
}