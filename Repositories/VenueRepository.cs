using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Data;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.Models;

namespace MiniEventTicketing.Repositories;

public class VenueRepository(ApplicationDbContext context) : IVenueRepository
{
    public IQueryable<Venue> GetQueryable()
        => context.Venues.AsNoTracking().OrderBy(v => v.Name);

    public async Task<IEnumerable<Venue>> GetAllAsync()
    {
        return await context.Venues.AsNoTracking().ToListAsync();
    }

    public async Task<Venue?> GetByIdTrackedAsync(Guid id)
    {
        return await context.Venues.FindAsync(id);
    }

    public async Task<Venue?> GetByIdAsync(Guid id) =>
    await context.Venues.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id);

    public void Add(Venue venue)
    {
        context.Venues.Add(venue);
    }

    public void Update(Venue venue, byte[] originalRowVersion)
    {
        var entry = context.Entry(venue);
        entry.Property(v => v.RowVersion).OriginalValue = originalRowVersion;
    }

    public void Delete(Venue venue)
    {
        context.Venues.Remove(venue);
    }
}
