using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.ViewModels.Dashboard;

namespace MiniEventTicketing.Services;

public class DashboardService(IDashboardRepository dashboardRepository) : IDashboardService
{
    public async Task<DashboardViewModel> GetDashboardAsync()
    {
        return new DashboardViewModel
        {
            GeneratedAt = DateTime.UtcNow,
            Venues = new VenueStats
            {
                Total                 = await dashboardRepository.GetVenueTotalAsync(),
                Active                = await dashboardRepository.GetVenueActiveAsync(),
                SoftDeleted           = await dashboardRepository.GetVenueSoftDeletedAsync(),
                CreatedOrUpdatedToday = await dashboardRepository.GetVenueCreatedOrUpdatedTodayAsync()
            },
            Events = new EventStats
            {
                Total                 = await dashboardRepository.GetEventTotalAsync(),
                Active                = await dashboardRepository.GetEventActiveAsync(),
                SoftDeleted           = await dashboardRepository.GetEventSoftDeletedAsync(),
                CreatedOrUpdatedToday = await dashboardRepository.GetEventCreatedOrUpdatedTodayAsync(),
                EventTable            = await dashboardRepository.GetEventSummaryTableAsync()
            },
            Security = new SecurityStats
            {
                AccessDeniedToday   = await dashboardRepository.GetAccessDeniedTodayAsync(),
                SensitiveOpsToday   = await dashboardRepository.GetSensitiveOpsTodayAsync(),
                UploadRejectedToday = await dashboardRepository.GetUploadRejectedTodayAsync()
            }
        };
    }
}
