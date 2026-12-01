namespace EventManagement.Application.Dashboard;

public interface IDashboardService
{
    Task<DashboardSummary> GetSummaryAsync();
    Task<List<EventReport>> GetEventReportsAsync();
}