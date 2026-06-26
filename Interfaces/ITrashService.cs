using MiniEventTicketing.Models;

namespace MiniEventTicketing.Interfaces;

public interface ITrashService
{
    Task<IEnumerable<Event>> GetDeletedEventsAsync();
    Task<IEnumerable<Venue>> GetDeletedVenuesAsync();
    
    Task<bool> RestoreEventAsync(Guid id);
    Task<bool> ForceDeleteEventAsync(Guid id);

    Task<bool> RestoreVenueAsync(Guid id);
    Task<bool> ForceDeleteVenueAsync(Guid id);
}
