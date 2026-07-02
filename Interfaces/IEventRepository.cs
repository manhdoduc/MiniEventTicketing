using MiniEventTicketing.Models;
using MiniEventTicketing.Options;

namespace MiniEventTicketing.Interfaces;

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

    Task AddAsync(Event eventEntity);
    Task UpdateAsync(Event eventEntity);
    Task DeleteAsync(Event eventEntity);

    IQueryable<Event> GetSearchQueryable(EventSearch request);

    // TicketType methods
    Task<TicketType?> GetTicketTypeByIdAsync(Guid id);
    Task<TicketType?> GetTicketTypeByIdTrackedAsync(Guid id);
    Task UpdateTicketTypeAsync(TicketType ticketType, byte[] originalRowVersion);
}
