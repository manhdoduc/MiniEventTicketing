using Microsoft.Extensions.Logging;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.Models;
using MiniEventTicketing.ViewModels.Trash;

namespace MiniEventTicketing.Services;

public class TrashService(
    ITrashRepository trashRepository, 
    IUnitOfWork unitOfWork,
    ILogger<TrashService> logger) : ITrashService
{
    public async Task<IEnumerable<TrashEventViewModel>> GetDeletedEventsAsync()
    {
        var events = await trashRepository.GetDeletedEventsAsync();
        return events.Select(e => new TrashEventViewModel
        {
            Id = e.Id,
            Title = e.Title,
            EventCode = e.EventCode,
            VenueName = e.Venue?.Name ?? string.Empty,
            DeletedAt = e.DeletedAt
        });
    }

    public async Task<IEnumerable<TrashVenueViewModel>> GetDeletedVenuesAsync()
    {
        var venues = await trashRepository.GetDeletedVenuesAsync();
        return venues.Select(v => new TrashVenueViewModel
        {
            Id = v.Id,
            Name = v.Name,
            City = v.City,
            Capacity = v.Capacity,
            DeletedAt = v.DeletedAt
        });
    }

    public async Task<bool> RestoreEventAsync(Guid id)
    {
        var e = await trashRepository.GetDeletedEventByIdAsync(id);
        if (e == null) return false;

        trashRepository.RestoreEvent(e);
        await unitOfWork.SaveChangesAsync();
        logger.LogInformation("Restored event {EventId} with title '{EventTitle}'", e.Id, e.Title);
        return true;
    }

    public async Task<bool> ForceDeleteEventAsync(Guid id)
    {
        var e = await trashRepository.GetDeletedEventByIdAsync(id);
        if (e == null) return false;

        trashRepository.ForceDeleteEvent(e);
        await unitOfWork.SaveChangesAsync();
        logger.LogInformation("Permanently deleted event {EventId} with title '{EventTitle}'", e.Id, e.Title);
        return true;
    }

    public async Task<bool> RestoreVenueAsync(Guid id)
    {
        var v = await trashRepository.GetDeletedVenueByIdAsync(id);
        if (v == null) return false;

        trashRepository.RestoreVenue(v);
        await unitOfWork.SaveChangesAsync();
        logger.LogInformation("Restored venue {VenueId} with name '{VenueName}'", v.Id, v.Name);
        return true;
    }

    public async Task<bool> ForceDeleteVenueAsync(Guid id)
    {
        var v = await trashRepository.GetDeletedVenueByIdAsync(id);
        if (v == null) return false;

        trashRepository.ForceDeleteVenue(v);
        await unitOfWork.SaveChangesAsync();
        logger.LogInformation("Permanently deleted venue {VenueId} with name '{VenueName}'", v.Id, v.Name);
        return true;
    }
}
