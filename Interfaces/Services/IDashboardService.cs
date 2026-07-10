using MiniEventTicketing.ViewModels.Dashboard;

namespace MiniEventTicketing.Interfaces.Services;

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardAsync();
}
