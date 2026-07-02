using MiniEventTicketing.Common;
using MiniEventTicketing.Common.Pagination;
using MiniEventTicketing.Enums;
using MiniEventTicketing.Interfaces;
using MiniEventTicketing.Models;
using MiniEventTicketing.Options;
using MiniEventTicketing.ViewModels.Event;
using Serilog;

namespace MiniEventTicketing.Services;

public class EventService(IEventRepository eventRepository, ICurrentUserService currentUser) : IEventService
{
    public Task<PageResult<EventViewModel>> GetPagedAsync(PaginationParameters pagination)
    {
        var query = eventRepository.GetQueryable().Select(e => new EventViewModel
        {
            Id            = e.Id,
            EventCode     = e.EventCode,
            Title         = e.Title,
            Description   = e.Description,
            BannerUrl     = e.BannerUrl,
            StartDate     = e.StartDate,
            EndDate       = e.EndDate,
            Status        = e.Status,
            VenueId       = e.VenueId,
            VenueName     = e.Venue!.Name,
            VenueCity     = e.Venue.City,
            OrganizerName = e.Organizer != null ? e.Organizer.UserName! : string.Empty,
            RowVersion    = e.RowVersion,
            TicketTypes   = e.TicketTypes.Select(t => new TicketTypeViewModel
            {
                Id             = t.Id,
                Name           = t.Name,
                Description    = t.Description,
                Price          = t.Price,
                TotalSeats     = t.TotalSeats,
                AvailableSeats = t.AvailableSeats
            })
        });
        return query.ToPageResultAsync(pagination);
    }

    public async Task<IEnumerable<EventViewModel>> GetAllAsync()
    {
        var events = await eventRepository.GetAllAsync();
        return events.Select(MapToViewModel);
    }

    public async Task<EventViewModel?> GetByIdAsync(Guid id)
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
            OrganizerId = currentUser.UserId,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            Status = model.Status,
            TicketTypes = model.TicketTypes?.Select(t => new TicketType
            {
                Name = t.Name,
                Description = t.Description,
                Price = t.Price,
                TotalSeats = t.TotalSeats,
                AvailableSeats = t.TotalSeats // Khởi tạo số ghế khả dụng bằng tổng số ghế
            }).ToList() ?? new List<TicketType>()
        };
        await eventRepository.AddAsync(eventEntity);

        Log.Information("User {UserId} created event {EventId} with title '{EventTitle}'", currentUser.UserId, eventEntity.Id, eventEntity.Title);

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
        eventEntity.RowVersion = model.RowVersion;

        try
        {
            await eventRepository.UpdateAsync(eventEntity);
            Log.Information("User {UserId} updated event {EventId} with title '{EventTitle}'", currentUser.UserId, eventEntity.Id, eventEntity.Title);
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException)
        {
            Log.Warning("User {UserId} attempted to update event {EventId} but it was modified by another user.", currentUser.UserId, eventEntity.Id);
            throw new InvalidOperationException("The event was modified by another user. Please refresh and try again.");
        }
        
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var eventEntity = await eventRepository.GetByIdTrackedAsync(id);
        if (eventEntity == null) return false;

        await eventRepository.DeleteAsync(eventEntity);
        Log.Information("User {UserId} deleted event {EventId} with title '{EventTitle}'", currentUser.UserId, eventEntity.Id, eventEntity.Title);
        return true;
    }

    public Task<PageResult<EventViewModel>> SearchAsync(EventSearch request)
    {
        var query = eventRepository.GetSearchQueryable(request).Select(e => new EventViewModel
        {
            Id            = e.Id,
            EventCode     = e.EventCode,
            Title         = e.Title,
            Description   = e.Description,
            BannerUrl     = e.BannerUrl,
            StartDate     = e.StartDate,
            EndDate       = e.EndDate,
            Status        = e.Status,
            VenueId       = e.VenueId,
            VenueName     = e.Venue!.Name,
            VenueCity     = e.Venue.City,
            OrganizerName = e.Organizer != null ? e.Organizer.UserName! : string.Empty,
            RowVersion    = e.RowVersion,
            TicketTypes   = e.TicketTypes.Select(t => new TicketTypeViewModel
            {
                Id             = t.Id,
                Name           = t.Name,
                Description    = t.Description,
                Price          = t.Price,
                TotalSeats     = t.TotalSeats,
                AvailableSeats = t.AvailableSeats
            })
        });
        return query.ToPageResultAsync(request);
    }

    public async Task<AdjustStockViewModel?> GetAdjustStockViewModelAsync(Guid ticketTypeId)
    {
        var ticketType = await eventRepository.GetTicketTypeByIdAsync(ticketTypeId);
        if (ticketType == null) return null;

        return new AdjustStockViewModel
        {
            TicketTypeId = ticketType.Id,
            EventId = ticketType.EventId,
            EventTitle = ticketType.Event?.Title ?? string.Empty,
            TicketTypeName = ticketType.Name,
            CurrentTotalSeats = ticketType.TotalSeats,
            CurrentAvailableSeats = ticketType.AvailableSeats,
            AdjustAmount = 0,
            RowVersion = ticketType.RowVersion
        };
    }

    public async Task<bool> AdjustStockAsync(AdjustStockViewModel model)
    {
        var ticketType = await eventRepository.GetTicketTypeByIdTrackedAsync(model.TicketTypeId);
        if (ticketType == null) return false;

        if (ticketType.TotalSeats + model.AdjustAmount < 0)
        {
            throw new InvalidOperationException("Tổng số lượng ghế sau khi điều chỉnh không được nhỏ hơn 0.");
        }
        
        if (ticketType.AvailableSeats + model.AdjustAmount < 0)
        {
            throw new InvalidOperationException("Số lượng ghế khả dụng sau khi điều chỉnh không được nhỏ hơn 0.");
        }

        // Validate Venue Capacity
        if (ticketType.Event?.Venue != null && model.AdjustAmount > 0)
        {
            var venueCapacity = ticketType.Event.Venue.TotalSeats;
            var currentTotalTicketSeats = ticketType.Event.TicketTypes.Sum(t => t.TotalSeats);
            if (currentTotalTicketSeats + model.AdjustAmount > venueCapacity)
            {
                throw new InvalidOperationException($"Điều chỉnh vượt quá sức chứa. Tổng số vé: {currentTotalTicketSeats + model.AdjustAmount}, Sức chứa địa điểm: {venueCapacity}");
            }
        }

        ticketType.TotalSeats += model.AdjustAmount;
        ticketType.AvailableSeats += model.AdjustAmount;
        ticketType.RowVersion = model.RowVersion;

        try
        {
            await eventRepository.UpdateTicketTypeAsync(ticketType);
            Log.Information("User {UserId} adjusted stock for TicketType {TicketTypeId}. Change: {ChangeAmount}, New Total: {TotalSeats}, New Available: {AvailableSeats}", 
                currentUser.UserId, ticketType.Id, model.AdjustAmount, ticketType.TotalSeats, ticketType.AvailableSeats);
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException)
        {
            Log.Warning("User {UserId} attempted to adjust stock for TicketType {TicketTypeId} but it was modified by another user.", currentUser.UserId, ticketType.Id);
            throw new InvalidOperationException("Thông tin vé đã bị thay đổi bởi người dùng khác. Vui lòng tải lại trang và thử lại.");
        }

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
        RowVersion = e.RowVersion,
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
