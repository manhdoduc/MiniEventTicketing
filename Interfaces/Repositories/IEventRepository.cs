using MiniEventTicketing.Common.fillter;
using MiniEventTicketing.Models;

namespace MiniEventTicketing.Interfaces.Repositories;

public interface IEventRepository
{
    /// <summary>Lấy tất cả Events, include Venue và TicketTypes (no-tracking)</summary>
    Task<IEnumerable<Event>> GetAllAsync();

    /// <summary>Trả về IQueryable (no-tracking, include Venue) để dùng với pagination</summary>
    IQueryable<Event> GetQueryable();

    /// <summary>Lấy Event theo Id, include Venue, Organizer và TicketTypes</summary>
    Task<Event?> GetByIdAsync(Guid id);

    /// <summary>Lấy Event theo Id (tracked, dùng cho Update/Delete)</summary>
    Task<Event?> GetByIdTrackedAsync(Guid id);

    void Add(Event eventEntity);
    void Update(Event eventEntity, byte[] originalRowVersion);
    void Delete(Event eventEntity);

    IQueryable<Event> GetSearchQueryable(EventSearch request);


}
