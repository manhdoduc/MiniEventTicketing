using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Data;
using MiniEventTicketing.Interfaces;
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

    public async Task<Venue?> GetByIdAsync(Guid id)
    {
        return await context.Venues.FindAsync(id);
    }

    public async Task AddAsync(Venue venue)
    {
        context.Venues.Add(venue);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Venue venue)
    {
        context.Venues.Update(venue);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Venue venue)
    {
        context.Venues.Remove(venue);
        await context.SaveChangesAsync();
    }
}
