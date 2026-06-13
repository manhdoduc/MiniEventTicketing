using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Data;
using MiniEventTicketing.Interfaces;
using MiniEventTicketing.Models;

namespace MiniEventTicketing.Repositories;

public class EventRepository(ApplicationDbContext context) : IEventRepository
{
    public async Task<IEnumerable<Event>> GetAllAsync()
    {
        return await context.Events
            .AsNoTracking()
            .Include(e => e.Venue)
            .Include(e => e.TicketTypes)
            .OrderByDescending(e => e.StartDate)
            .ToListAsync();
    }

    public async Task<Event?> GetByIdAsync(int id)
    {
        return await context.Events
            .AsNoTracking()
            .Include(e => e.Venue)
            .Include(e => e.Organizer)
            .Include(e => e.TicketTypes)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<Event?> GetByIdTrackedAsync(int id)
    {
        return await context.Events.FindAsync(id);
    }

    public async Task AddAsync(Event eventEntity)
    {
        context.Events.Add(eventEntity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Event eventEntity)
    {
        context.Events.Update(eventEntity);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Event eventEntity)
    {
        context.Events.Remove(eventEntity);
        await context.SaveChangesAsync();
    }
}
