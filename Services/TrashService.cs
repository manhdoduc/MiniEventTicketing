using MiniEventTicketing.Interfaces;
using MiniEventTicketing.Models;
using Serilog;

namespace MiniEventTicketing.Services;

public class TrashService(ITrashRepository trashRepository) : ITrashService
{
    public async Task<IEnumerable<Event>> GetDeletedEventsAsync()
    {
        return await trashRepository.GetDeletedEventsAsync();
    }

    public async Task<IEnumerable<Venue>> GetDeletedVenuesAsync()
    {
        return await trashRepository.GetDeletedVenuesAsync();
    }

    public async Task<bool> RestoreEventAsync(Guid id)
    {
        var e = await trashRepository.GetDeletedEventByIdAsync(id);
        if (e == null) return false;

        await trashRepository.RestoreEventAsync(e);
        Log.Information("Restored event {EventId} with title '{EventTitle}'", e.Id, e.Title);
        return true;
    }

    public async Task<bool> ForceDeleteEventAsync(Guid id)
    {
        var e = await trashRepository.GetDeletedEventByIdAsync(id);
        if (e == null) return false;

        await trashRepository.ForceDeleteEventAsync(e);
        Log.Information("Permanently deleted event {EventId} with title '{EventTitle}'", e.Id, e.Title);
        return true;
    }

    public async Task<bool> RestoreVenueAsync(Guid id)
    {
        var v = await trashRepository.GetDeletedVenueByIdAsync(id);
        if (v == null) return false;

        await trashRepository.RestoreVenueAsync(v);
        Log.Information("Restored venue {VenueId} with name '{VenueName}'", v.Id, v.Name);
        return true;
    }

    public async Task<bool> ForceDeleteVenueAsync(Guid id)
    {
        var v = await trashRepository.GetDeletedVenueByIdAsync(id);
        if (v == null) return false;

        await trashRepository.ForceDeleteVenueAsync(v);
        Log.Information("Permanently deleted venue {VenueId} with name '{VenueName}'", v.Id, v.Name);
        return true;
    }
}
