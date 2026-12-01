namespace EventManagement.Application.Dashboard;

public class DashboardSummary
{
    public int TotalUsers { get; set; }
    public int TotalEvents { get; set; }
    public int PublishedEvents { get; set; }
    public int TotalBookings { get; set; }
    public int ConfirmedBookings { get; set; }
    public int WaitlistedBookings { get; set; }
}