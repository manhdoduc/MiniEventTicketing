using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Common.Filters;
using MiniEventTicketing.Data;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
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

    public async Task<Event?> GetForUpdateAsync(Guid id)
    {
        return await context.Events.FindAsync(id);
    }

    public void Add(Event eventEntity)
    {
        context.Events.Add(eventEntity);
    }

    public void Update(Event eventEntity, byte[] originalRowVersion)
    {
        var entry = context.Entry(eventEntity);
        entry.Property(e => e.RowVersion).OriginalValue = originalRowVersion;
    }

    public void Delete(Event eventEntity)
    {
        context.Events.Remove(eventEntity);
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

    public async Task<IEnumerable<Event>> GetActivePublishedEventsAsync(Guid? selectedEventId = null)
    {
        var now = DateTime.UtcNow;
        return await context.Events
            .AsNoTracking()
            .Where(e => (e.Status == Enums.EventStatus.Published && e.EndDate > now)
                     || (selectedEventId.HasValue && e.Id == selectedEventId.Value))
            .OrderBy(e => e.StartDate)
            .ToListAsync();
    }

    public async Task<List<Event>> GetEventsToCompleteAsync()
    {
        return await context.Events
            .Where(e => e.Status == Enums.EventStatus.Published && e.EndDate <= DateTime.UtcNow)
            .ToListAsync();
    }

    public async Task<List<Event>> GetEventsToCleanupAsync()
    {
        var oneDayAgo = DateTime.UtcNow.AddDays(-1);
        return await context.Events
            .Where(e => (e.Status == Enums.EventStatus.Completed && e.EndDate <= oneDayAgo)
                     || (e.Status == Enums.EventStatus.Cancelled && (e.UpdatedAt ?? e.CreatedAt) <= oneDayAgo))
            .ToListAsync();
    }
}
