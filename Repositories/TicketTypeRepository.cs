using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Data;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.Models;

namespace MiniEventTicketing.Repositories;

public class TicketTypeRepository(ApplicationDbContext context) : ITicketTypeRepository
{
    public async Task<TicketType?> GetTicketTypeByIdAsync(Guid id)
    {
        return await context.TicketTypes
            .AsNoTracking()
            .Include(t => t.Event)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<TicketType?> GetTicketTypeByIdTrackedAsync(Guid id)
    {
        return await context.TicketTypes
            .Include(t => t.Event)
                .ThenInclude(e => e.Venue)
            .Include(t => t.Event)
                .ThenInclude(e => e.TicketTypes)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public void UpdateTicketType(TicketType ticketType, byte[] originalRowVersion)
    {
        var entry = context.Entry(ticketType);
        entry.Property(t => t.RowVersion).OriginalValue = originalRowVersion;
        entry.Property(t => t.RowVersion).IsModified = false;
    }
}
