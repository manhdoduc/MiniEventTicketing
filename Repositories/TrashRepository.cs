using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Data;
using MiniEventTicketing.Interfaces;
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

    public async Task RestoreEventAsync(Event eventEntity)
    {
        eventEntity.IsDeleted = false;
        eventEntity.DeletedAt = null;
        await context.SaveChangesAsync();
    }

    public async Task ForceDeleteEventAsync(Event eventEntity)
    {
        context.Events.Remove(eventEntity);
        await context.SaveChangesAsync();
    }

    public async Task RestoreVenueAsync(Venue venueEntity)
    {
        venueEntity.IsDeleted = false;
        venueEntity.DeletedAt = null;
        await context.SaveChangesAsync();
    }

    public async Task ForceDeleteVenueAsync(Venue venueEntity)
    {
        context.Venues.Remove(venueEntity);
        await context.SaveChangesAsync();
    }
}
