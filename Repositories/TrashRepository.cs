using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Data;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.Models;

namespace MiniEventTicketing.Repositories;

public class TrashRepository(ApplicationDbContext context) : ITrashRepository
{
    public async Task<IEnumerable<Event>> GetDeletedEventsAsync()
    {
        return await context.Events
            .IgnoreQueryFilters()
            .Where(e => e.IsDeleted)
            .Include(e => e.Venue)
            .ToListAsync();
    }

    public async Task<IEnumerable<Venue>> GetDeletedVenuesAsync()
    {
        return await context.Venues
            .IgnoreQueryFilters()
            .Where(v => v.IsDeleted)
            .ToListAsync();
    }

    public async Task<Event?> GetDeletedEventByIdAsync(Guid id)
    {
        return await context.Events
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<Venue?> GetDeletedVenueByIdAsync(Guid id)
    {
        return await context.Venues
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public void RestoreEvent(Event eventEntity)
    {
        eventEntity.IsDeleted = false;
        eventEntity.DeletedAt = null;
    }

    public void ForceDeleteEvent(Event eventEntity)
    {
        context.Events.Remove(eventEntity);
    }

    public void RestoreVenue(Venue venueEntity)
    {
        venueEntity.IsDeleted = false;
        venueEntity.DeletedAt = null;
    }

    public void ForceDeleteVenue(Venue venueEntity)
    {
        context.Venues.Remove(venueEntity);
    }
}
