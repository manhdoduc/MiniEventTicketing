using MiniEventTicketing.ViewModels.Dashboard;

namespace MiniEventTicketing.Interfaces.Repositories;

public interface IDashboardRepository
{
    // ── Venue Stats ─────────────────────────────────────────────────────────
    Task<int> GetVenueTotalAsync();
    Task<int> GetVenueActiveAsync();
    Task<int> GetVenueSoftDeletedAsync();
    Task<int> GetVenueCreatedOrUpdatedTodayAsync();

    // ── Event Stats ─────────────────────────────────────────────────────────
    Task<int> GetEventTotalAsync();
    Task<int> GetEventActiveAsync();
    Task<int> GetEventSoftDeletedAsync();
    Task<int> GetEventCreatedOrUpdatedTodayAsync();

    // ── Event Table ─────────────────────────────────────────────────────────
    Task<IReadOnlyList<EventSummaryRow>> GetEventSummaryTableAsync();

    // ── Security Metrics ────────────────────────────────────────────────────
    Task<int> GetAccessDeniedTodayAsync();
    Task<int> GetSensitiveOpsTodayAsync();
    Task<int> GetUploadRejectedTodayAsync();
}
