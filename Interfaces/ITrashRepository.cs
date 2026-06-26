using MiniEventTicketing.Models;

namespace MiniEventTicketing.Interfaces;

public interface ITrashRepository
{
    Task<IEnumerable<Event>> GetDeletedEventsAsync();
    Task<IEnumerable<Venue>> GetDeletedVenuesAsync();
    
    Task<Event?> GetDeletedEventByIdAsync(Guid id);
    Task<Venue?> GetDeletedVenueByIdAsync(Guid id);

    Task RestoreEventAsync(Event eventEntity);
    Task ForceDeleteEventAsync(Event eventEntity);

    Task RestoreVenueAsync(Venue venueEntity);
    Task ForceDeleteVenueAsync(Venue venueEntity);
}
