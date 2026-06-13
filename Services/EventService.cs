using MiniEventTicketing.Enums;
using MiniEventTicketing.Interfaces;
using MiniEventTicketing.Models;
using MiniEventTicketing.ViewModels.Event;

namespace MiniEventTicketing.Services;

public class EventService(IEventRepository eventRepository) : IEventService
{
    public async Task<IEnumerable<EventViewModel>> GetAllAsync()
    {
        var events = await eventRepository.GetAllAsync();
        return events.Select(MapToViewModel);
    }

    public async Task<EventViewModel?> GetByIdAsync(int id)
    {
        var eventEntity = await eventRepository.GetByIdAsync(id);
        if (eventEntity == null) return null;

        return MapToViewModel(eventEntity);
    }

    public async Task<EventViewModel> CreateAsync(EventCreateViewModel model)
    {
        var eventEntity = new Event
        {
            EventCode = GenerateEventCode(),
            Title = model.Title,
            Description = model.Description,
            BannerUrl = model.BannerUrl,
            SeatingMapUrl = model.SeatingMapUrl,
            VenueId = model.VenueId,
            OrganizerId = model.OrganizerId,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            Status = model.Status
        };

        await eventRepository.AddAsync(eventEntity);

        // Fetch lại với relations để trả về ViewModel đầy đủ
        var created = await eventRepository.GetByIdAsync(eventEntity.Id);
        return MapToViewModel(created!);
    }

    public async Task<bool> UpdateAsync(EventUpdateViewModel model)
    {
        var eventEntity = await eventRepository.GetByIdTrackedAsync(model.Id);
        if (eventEntity == null) return false;

        eventEntity.Title = model.Title;
        eventEntity.Description = model.Description;
        eventEntity.BannerUrl = model.BannerUrl;
        eventEntity.SeatingMapUrl = model.SeatingMapUrl;
        eventEntity.VenueId = model.VenueId;
        eventEntity.StartDate = model.StartDate;
        eventEntity.EndDate = model.EndDate;
        eventEntity.Status = model.Status;

        await eventRepository.UpdateAsync(eventEntity);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var eventEntity = await eventRepository.GetByIdTrackedAsync(id);
        if (eventEntity == null) return false;

        await eventRepository.DeleteAsync(eventEntity);
        return true;
    }

    // ─── Private Helpers ───────────────────────────────────────────────────────

    private static EventViewModel MapToViewModel(Event e) => new()
    {
        Id = e.Id,
        EventCode = e.EventCode,
        Title = e.Title,
        Description = e.Description,
        BannerUrl = e.BannerUrl,
        StartDate = e.StartDate,
        EndDate = e.EndDate,
        Status = e.Status,
        VenueId = e.VenueId,
        VenueName = e.Venue?.Name ?? string.Empty,
        VenueCity = e.Venue?.City ?? string.Empty,
        OrganizerName = e.Organizer?.FullName ?? string.Empty,
        TicketTypes = e.TicketTypes.Select(t => new TicketTypeViewModel
        {
            Id             = t.Id,
            Name           = t.Name,
            Description    = t.Description,
            Price          = t.Price,
            TotalSeats     = t.TotalSeats,
            AvailableSeats = t.AvailableSeats
        })
    };

    /// <summary>Sinh EventCode theo format EVT-YYYYMMDD-XXXX (random 4 ký tự)</summary>
    private static string GenerateEventCode()
    {
        var datePart = DateTime.UtcNow.ToString("yyyyMMdd");
        var randomPart = Guid.NewGuid().ToString("N")[..4].ToUpper();
        return $"EVT-{datePart}-{randomPart}";
    }
}
