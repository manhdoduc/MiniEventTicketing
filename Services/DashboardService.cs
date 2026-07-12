using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.ViewModels.Dashboard;

using Microsoft.Extensions.DependencyInjection;

namespace MiniEventTicketing.Services;

public class DashboardService(IServiceScopeFactory scopeFactory) : IDashboardService
{
    public async Task<DashboardViewModel> GetDashboardAsync()
    {
        // EF Core DbContext không thread-safe (không cho phép nhiều query chạy song song trên cùng 1 instance).
        // Để áp dụng Option 1 (Task.WhenAll), ta cần tạo ServiceScope riêng cho mỗi Task.
        async Task<T> RunInScope<T>(Func<IDashboardRepository, Task<T>> action)
        {
            using var scope = scopeFactory.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<IDashboardRepository>();
            return await action(repo);
        }

        // Khởi tạo các task chạy song song
        var venueTotalTask                 = RunInScope(r => r.GetVenueTotalAsync());
        var venueActiveTask                = RunInScope(r => r.GetVenueActiveAsync());
        var venueSoftDeletedTask           = RunInScope(r => r.GetVenueSoftDeletedAsync());
        var venueCreatedOrUpdatedTodayTask = RunInScope(r => r.GetVenueCreatedOrUpdatedTodayAsync());

        var eventTotalTask                 = RunInScope(r => r.GetEventTotalAsync());
        var eventActiveTask                = RunInScope(r => r.GetEventActiveAsync());
        var eventSoftDeletedTask           = RunInScope(r => r.GetEventSoftDeletedAsync());
        var eventCreatedOrUpdatedTodayTask = RunInScope(r => r.GetEventCreatedOrUpdatedTodayAsync());
        var eventTableTask                 = RunInScope(r => r.GetEventSummaryTableAsync());

        var accessDeniedTask               = RunInScope(r => r.GetAccessDeniedTodayAsync());
        var sensitiveOpsTask               = RunInScope(r => r.GetSensitiveOpsTodayAsync());
        var uploadRejectedTask             = RunInScope(r => r.GetUploadRejectedTodayAsync());

        // Chờ tất cả hoàn thành cùng lúc (tiết kiệm thời gian I/O)
        await Task.WhenAll(
            venueTotalTask, venueActiveTask, venueSoftDeletedTask, venueCreatedOrUpdatedTodayTask,
            eventTotalTask, eventActiveTask, eventSoftDeletedTask, eventCreatedOrUpdatedTodayTask, eventTableTask,
            accessDeniedTask, sensitiveOpsTask, uploadRejectedTask
        );

        return new DashboardViewModel
        {
            GeneratedAt = DateTime.UtcNow,
            Venues = new VenueStats
            {
                Total                 = venueTotalTask.Result,
                Active                = venueActiveTask.Result,
                SoftDeleted           = venueSoftDeletedTask.Result,
                CreatedOrUpdatedToday = venueCreatedOrUpdatedTodayTask.Result
            },
            Events = new EventStats
            {
                Total                 = eventTotalTask.Result,
                Active                = eventActiveTask.Result,
                SoftDeleted           = eventSoftDeletedTask.Result,
                CreatedOrUpdatedToday = eventCreatedOrUpdatedTodayTask.Result,
                EventTable            = eventTableTask.Result
            },
            Security = new SecurityStats
            {
                AccessDeniedToday   = accessDeniedTask.Result,
                SensitiveOpsToday   = sensitiveOpsTask.Result,
                UploadRejectedToday = uploadRejectedTask.Result
            }
        };
    }
}
