using MiniEventTicketing.ViewModels.Dashboard;

namespace MiniEventTicketing.Interfaces;

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardAsync();
}
