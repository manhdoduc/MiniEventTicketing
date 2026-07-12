using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Data;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.ViewModels.Dashboard;


namespace MiniEventTicketing.Repositories;

public class DashboardRepository(ApplicationDbContext context) : IDashboardRepository
{
    // ── Venue Stats ──────────────────────────────────────────────────────────

    /// <summary>Tổng số Venue (bao gồm cả đã xóa mềm) — AsNoTracking</summary>
    public Task<int> GetVenueTotalAsync()
        => context.Venues
            .IgnoreQueryFilters()
            .AsNoTracking()
            .CountAsync();

    /// <summary>Số Venue đang hoạt động (chưa xóa mềm) — AsNoTracking</summary>
    public Task<int> GetVenueActiveAsync()
        => context.Venues
            .IgnoreQueryFilters()
            .AsNoTracking()
            .CountAsync(v => !v.IsDeleted);

    /// <summary>Số Venue đã xóa mềm — AsNoTracking</summary>
    public Task<int> GetVenueSoftDeletedAsync()
        => context.Venues
            .IgnoreQueryFilters()
            .AsNoTracking()
            .CountAsync(v => v.IsDeleted);

    /// <summary>Số Venue được tạo hoặc cập nhật trong ngày hôm nay (UTC) — AsNoTracking</summary>
    public Task<int> GetVenueCreatedOrUpdatedTodayAsync()
    {
        var today = DateTime.UtcNow.Date;
        return context.Venues
            .IgnoreQueryFilters()
            .AsNoTracking()
            .CountAsync(v =>
                v.CreatedAt.Date == today ||
                (v.UpdatedAt != null && v.UpdatedAt.Value.Date == today));
    }

    // ── Event Stats ──────────────────────────────────────────────────────────

    /// <summary>Tổng số Event (bao gồm cả đã xóa mềm) — AsNoTracking</summary>
    public Task<int> GetEventTotalAsync()
        => context.Events
            .IgnoreQueryFilters()
            .AsNoTracking()
            .CountAsync();

    /// <summary>Số Event đang hoạt động (chưa xóa mềm) — AsNoTracking</summary>
    public Task<int> GetEventActiveAsync()
        => context.Events
            .IgnoreQueryFilters()
            .AsNoTracking()
            .CountAsync(e => !e.IsDeleted);

    /// <summary>Số Event đã xóa mềm — AsNoTracking</summary>
    public Task<int> GetEventSoftDeletedAsync()
        => context.Events
            .IgnoreQueryFilters()
            .AsNoTracking()
            .CountAsync(e => e.IsDeleted);

    /// <summary>Số Event được tạo hoặc cập nhật trong ngày hôm nay (UTC) — AsNoTracking</summary>
    public Task<int> GetEventCreatedOrUpdatedTodayAsync()
    {
        var today = DateTime.UtcNow.Date;
        return context.Events
            .IgnoreQueryFilters()
            .AsNoTracking()
            .CountAsync(e =>
                e.CreatedAt.Date == today ||
                (e.UpdatedAt != null && e.UpdatedAt.Value.Date == today));
    }

    // ── Event Table ──────────────────────────────────────────────────────────

    /// <summary>
    /// Bảng tóm tắt các Event (chỉ lấy event chưa xóa mềm):
    /// EventCode, Title, VenueName, Thời gian, TổngSeat, SốĐãBooking.
    /// Sử dụng AsNoTracking.
    /// </summary>
    public async Task<IReadOnlyList<EventSummaryRow>> GetEventSummaryTableAsync()
    {
        var rows = await context.Events
            .AsNoTracking()                          // global filter: !IsDeleted
            .Include(e => e.Venue)
            .Include(e => e.TicketTypes)
            .Include(e => e.Bookings)
            .OrderByDescending(e => e.StartDate)
            .Select(e => new EventSummaryRow
            {
                EventCode  = e.EventCode,
                Title      = e.Title,
                VenueName  = e.Venue.Name,
                StartDate  = e.StartDate,
                EndDate    = e.EndDate,
                TotalSeats = e.TicketTypes.Sum(t => t.TotalSeats),
                BookedSeats = e.TicketTypes.Sum(t => t.TotalSeats - t.AvailableSeats),
                Status     = e.Status.ToString()
            })
            .ToListAsync();

        return rows;
    }

    // ── Security Metrics ────────────────────────────────────────────────────
    public async Task<int> GetAccessDeniedTodayAsync()
    {
        var today = DateTime.UtcNow.Date;
        return await context.SecurityLogs
            .AsNoTracking()
            .CountAsync(s => s.Action == "AccessDenied" && s.CreatedAt >= today);
    }

    public async Task<int> GetSensitiveOpsTodayAsync()
    {
        var today = DateTime.UtcNow.Date;
        return await context.SecurityLogs
            .AsNoTracking()
            .CountAsync(s => s.Action.StartsWith("SensitiveOp:") && s.CreatedAt >= today);
    }

    public async Task<int> GetUploadRejectedTodayAsync()
    {
        var today = DateTime.UtcNow.Date;
        return await context.SecurityLogs
            .AsNoTracking()
            .CountAsync(s => s.Action == "UploadRejected" && s.CreatedAt >= today);
    }
}
