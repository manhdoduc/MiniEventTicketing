using Azure.Core;
using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Data;
using MiniEventTicketing.Interfaces;
using MiniEventTicketing.Models;
using MiniEventTicketing.Options;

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

    public IQueryable<Event> GetQueryable()
        => context.Events
            .AsNoTracking()
            .Include(e => e.Venue)
            .Include(e => e.TicketTypes)
            .OrderByDescending(e => e.StartDate);

    public async Task<Event?> GetByIdAsync(Guid id)
    {
        return await context.Events
            .AsNoTracking()
            .Include(e => e.Venue)
            .Include(e => e.Organizer)
            .Include(e => e.TicketTypes)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<Event?> GetByIdTrackedAsync(Guid id)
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
    public IQueryable<Event> GetSearchQueryable(EventSearch request)
    {
        var query = context.Events.AsNoTracking()
            .Include(e => e.Venue)
            .Include(e => e.Organizer)
            .Include(e => e.TicketTypes)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Keyword))
            query = query.Where(e =>
                e.Title.Contains(request.Keyword) ||
                (e.Description != null && e.Description.Contains(request.Keyword)));

        if (request.FromDate.HasValue)
            query = query.Where(e => e.StartDate >= request.FromDate.Value);

        if (request.ToDate.HasValue)
            query = query.Where(e => e.EndDate <= request.ToDate.Value);

        if (request.Status.HasValue)
            query = query.Where(e => e.Status == request.Status.Value);

        if (request.VenueId.HasValue)
            query = query.Where(e => e.VenueId == request.VenueId.Value);

        if (request.OrganizerId.HasValue)
            query = query.Where(e => e.OrganizerId == request.OrganizerId.Value);

        // Sort
        query = request.SortBy switch
        {
            "Title" => request.Descending ? query.OrderByDescending(e => e.Title)
                                              : query.OrderBy(e => e.Title),
            _ => request.Descending ? query.OrderByDescending(e => e.StartDate)
                                              : query.OrderBy(e => e.StartDate),
        };
        return query;
    }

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

    public async Task UpdateTicketTypeAsync(TicketType ticketType, byte[] originalRowVersion)
    {
        // ✅ Đặt OriginalValue = RowVersion từ form (giá trị người dùng đọc lúc mở trang).
        // EF Core sẽ sinh: UPDATE ... WHERE RowVersion = @originalRowVersion
        // Nếu DB đã có RowVersion khác (ai update trước) → DbUpdateConcurrencyException
        var entry = context.Entry(ticketType);
        entry.Property(t => t.RowVersion).OriginalValue = originalRowVersion;
        entry.Property(t => t.RowVersion).IsModified = false;

        await context.SaveChangesAsync();
    }
}
