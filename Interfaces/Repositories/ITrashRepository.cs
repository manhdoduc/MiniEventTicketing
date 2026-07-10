using MiniEventTicketing.Models;

namespace MiniEventTicketing.Interfaces.Repositories;

public interface ITrashRepository
{
    Task<IEnumerable<Event>> GetDeletedEventsAsync();
    Task<IEnumerable<Venue>> GetDeletedVenuesAsync();
    
    Task<Event?> GetDeletedEventByIdAsync(Guid id);
    Task<Venue?> GetDeletedVenueByIdAsync(Guid id);

    void RestoreEvent(Event eventEntity);
    void ForceDeleteEvent(Event eventEntity);

    void RestoreVenue(Venue venueEntity);
    void ForceDeleteVenue(Venue venueEntity);
}
