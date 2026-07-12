using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using MiniEventTicketing.Common;
using MiniEventTicketing.Common.fillter;
using MiniEventTicketing.Common.Pagination;
using MiniEventTicketing.Enums;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.Interfaces.Storage;
using MiniEventTicketing.Models;
using MiniEventTicketing.ViewModels.Event;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MiniEventTicketing.Services;

public class EventService(
    IEventRepository eventRepository,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser, 
    ILogger<EventService> logger,
    IStorageServices storageService) : IEventService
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
        eventRepository.Add(eventEntity);
        await unitOfWork.SaveChangesAsync();

        logger.LogInformation("User {UserId} created event {EventId} with title '{EventTitle}'", currentUser.UserId, eventEntity.Id, eventEntity.Title);

        // Fetch lại với relations để trả về ViewModel đầy đủ
        var created = await eventRepository.GetByIdAsync(eventEntity.Id);
        return MapToViewModel(created!);
    }

    public async Task<bool> UpdateAsync(EventUpdateViewModel model)
    {
        var eventEntity = await eventRepository.GetByIdTrackedAsync(model.Id);
        if (eventEntity == null) return false;

        if (eventEntity.OrganizerId != currentUser.UserId) return false; // Ensure the current user is the organizer of the event

        eventEntity.Title = model.Title;
        eventEntity.Description = model.Description;
        eventEntity.BannerUrl = model.BannerUrl;
        eventEntity.VenueId = model.VenueId;
        eventEntity.StartDate = model.StartDate;
        eventEntity.EndDate = model.EndDate;
        eventEntity.Status = model.Status;

        try
        {
            eventRepository.Update(eventEntity, model.RowVersion);
            await unitOfWork.SaveChangesAsync();
            logger.LogInformation("User {UserId} updated event {EventId} with title '{EventTitle}'", currentUser.UserId, eventEntity.Id, eventEntity.Title);
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException)
        {
            logger.LogWarning("User {UserId} attempted to update event {EventId} but it was modified by another user.", currentUser.UserId, eventEntity.Id);
            throw new InvalidOperationException("The event was modified by another user. Please refresh and try again.");
        }
        
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var eventEntity = await eventRepository.GetByIdTrackedAsync(id);
        if (eventEntity == null) return false;
        
        if (eventEntity.OrganizerId != currentUser.UserId) return false; 

        eventRepository.Delete(eventEntity);
        await unitOfWork.SaveChangesAsync();
        logger.LogInformation("User {UserId} deleted event {EventId} with title '{EventTitle}'", currentUser.UserId, eventEntity.Id, eventEntity.Title);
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


    public async Task<string> UploadBannerAsync(IFormFile file, Guid eventId)
    {
        // 1. Check if the user exists
        Guid userId = currentUser.UserId;// Override the userId with the current user's ID to ensure users can only upload their own avatars
        string userIdString = userId.ToString();

        var eventImg = await eventRepository.GetByIdTrackedAsync(eventId);
        if (eventImg is null)
            throw new InvalidOperationException("Event not found");

        if (eventImg.OrganizerId != userId)
            throw new UnauthorizedAccessException("You are not authorized to upload a banner for this event.");

        // 2. Upload file mới
        var uploadResult = await storageService.UploadImageAsync(file, userIdString, "banners", 500, 500);
        if (uploadResult.IsNullOrEmpty())
        {
            throw new InvalidOperationException("File upload failed");
        }

        var ImgUrl = uploadResult;

        // Lưu lại link cũ để xóa sau
        var oldAvatarUrl = eventImg.BannerUrl;

        // 3. Cập nhật link mới vào DB
        eventImg.BannerUrl = ImgUrl;
        try
        {
            eventRepository.Update(eventImg, eventImg.RowVersion);
            await unitOfWork.SaveChangesAsync();
        }
        catch (Exception)
        {
            // 4. Nếu DB lỗi -> Xóa file MỚI (Rollback)
            await storageService.DeleteFile(ImgUrl);
            throw new InvalidOperationException("Failed to update event avatar in the database");
        }

        // 5. Nếu DB THÀNH CÔNG -> Lúc này mới xóa file CŨ (Dọn rác)
        if (!string.IsNullOrEmpty(oldAvatarUrl))
        {
            // Thêm ! để báo cho VS biết oldAvatarUrl chắc chắn không null ở đây
            await storageService.DeleteFile(oldAvatarUrl!);
        }

        // Trả về link ảnh mới để Frontend hiển thị luôn, đừng trả về text "Success"
        return ImgUrl;
    }

    public async Task<string> GetImageUrlAsync(Guid eventId)
    {
        var eventImg = await eventRepository.GetByIdAsync(eventId);
        if (eventImg == null)
            throw new InvalidOperationException("Event not found");
        return eventImg.BannerUrl ?? string.Empty;
    }

    public async Task<bool> DeleteImageAsync(Guid eventId)
    {
        var eventImg = await eventRepository.GetByIdTrackedAsync(eventId);
        if (eventImg == null)
            throw new InvalidOperationException("Event not found");

        if(eventImg.OrganizerId != currentUser.UserId)
            throw new UnauthorizedAccessException("You are not authorized to delete the banner for this event.");

        var oldAvatarUrl = eventImg.BannerUrl;
        if (string.IsNullOrEmpty(oldAvatarUrl))
            throw new InvalidOperationException("No image to remove.");

        eventImg.BannerUrl = null;
        eventRepository.Update(eventImg, eventImg.RowVersion);
        await unitOfWork.SaveChangesAsync();

        await storageService.DeleteFile(oldAvatarUrl);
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

    /// <summary>Sinh EventCode theo format EVT-YYYYMMDD-XXXXXXXX (random 8 ký tự)</summary>
    private static string GenerateEventCode()
    {
        var datePart = DateTime.UtcNow.ToString("yyyyMMdd");
        var randomPart = Guid.NewGuid().ToString("N")[..8].ToUpper();
        return $"EVT-{datePart}-{randomPart}";
    }
}
