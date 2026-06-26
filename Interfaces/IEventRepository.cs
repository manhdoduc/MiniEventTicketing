using MiniEventTicketing.Models;
using MiniEventTicketing.Options;

namespace MiniEventTicketing.Interfaces;

public interface IEventRepository
{
    /// <summary>Lấy tất cả Events, include Venue và TicketTypes (no-tracking)</summary>
    Task<IEnumerable<Event>> GetAllAsync();

    /// <summary>Lấy Event theo Id, include Venue, Organizer và TicketTypes</summary>
    Task<Event?> GetByIdAsync(Guid id);

    /// <summary>Lấy Event theo Id (tracked, dùng cho Update/Delete)</summary>
    Task<Event?> GetByIdTrackedAsync(Guid id);

    Task AddAsync(Event eventEntity);
    Task UpdateAsync(Event eventEntity);
    Task DeleteAsync(Event eventEntity);

    Task<IEnumerable<Event>> EventSearchAsync(EventSearch request);

    // TicketType methods
    Task<TicketType?> GetTicketTypeByIdAsync(Guid id);
    Task<TicketType?> GetTicketTypeByIdTrackedAsync(Guid id);
    Task UpdateTicketTypeAsync(TicketType ticketType);
}
