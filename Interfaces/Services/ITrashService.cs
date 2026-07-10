using MiniEventTicketing.ViewModels.Trash;

namespace MiniEventTicketing.Interfaces.Services;

public interface ITrashService
{
    Task<IEnumerable<TrashEventViewModel>> GetDeletedEventsAsync();
    Task<IEnumerable<TrashVenueViewModel>> GetDeletedVenuesAsync();
    
    Task<bool> RestoreEventAsync(Guid id);
    Task<bool> ForceDeleteEventAsync(Guid id);

    Task<bool> RestoreVenueAsync(Guid id);
    Task<bool> ForceDeleteVenueAsync(Guid id);
}
