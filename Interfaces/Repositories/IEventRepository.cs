using MiniEventTicketing.Common.Filters;
using MiniEventTicketing.Models;

namespace MiniEventTicketing.Interfaces.Repositories;

public interface IEventRepository
{
    /// <summary>Lấy tất cả Events, include Venue và TicketTypes (no-tracking)</summary>
    Task<IEnumerable<Event>> GetAllAsync();

    /// <summary>Trả về IQueryable (no-tracking, include Venue) để dùng với pagination</summary>
    IQueryable<Event> GetQueryable();

    /// <summary>Lấy Event theo Id, include Venue, Organizer và TicketTypes (no-tracking)</summary>
    Task<Event?> GetByIdAsync(Guid id);

    /// <summary>Lấy Event theo Id để chỉnh sửa / cập nhật</summary>
    Task<Event?> GetForUpdateAsync(Guid id);

    void Add(Event eventEntity);
    void Update(Event eventEntity, byte[] originalRowVersion);
    void Delete(Event eventEntity);

    IQueryable<Event> GetSearchQueryable(EventSearch request);

    /// <summary>Lấy danh sách các sự kiện đang mở bán và còn hạn để phục vụ đặt vé</summary>
    Task<IEnumerable<Event>> GetActivePublishedEventsAsync(Guid? selectedEventId = null);

    /// <summary>Lấy danh sách sự kiện Published đã kết thúc (EndDate <= Now) để chuyển sang Completed</summary>
    Task<List<Event>> GetEventsToCompleteAsync();

    /// <summary>Lấy danh sách sự kiện Completed hoặc Cancelled quá 1 ngày để tự động xóa mềm</summary>
    Task<List<Event>> GetEventsToCleanupAsync();
}
