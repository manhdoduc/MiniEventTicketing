using Microsoft.Extensions.Logging;
using MiniEventTicketing.Common;
using MiniEventTicketing.Common.Pagination;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.Models;
using MiniEventTicketing.Interfaces.Storage;
using MiniEventTicketing.ViewModels.Venue;

namespace MiniEventTicketing.Services;

public class VenueService(
    IVenueRepository venueRepository, 
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser, 
    IStorageServices storageService,
    ILogger<VenueService> logger) : IVenueService
{
    public Task<PageResult<VenueViewModel>> GetPagedAsync(PaginationParameters pagination)
    {
        var query = venueRepository.GetQueryable().Select(v => new VenueViewModel
        {
            Id          = v.Id,
            Name        = v.Name,
            Address     = v.Address,
            City        = v.City,
            Capacity    = v.Capacity,
            TotalSeats  = v.TotalSeats,
            Description = v.Description,
            ImageUrl    = v.ImageUrl,
            RowVersion  = v.RowVersion
        });
        return query.ToPageResultAsync(pagination);
    }

    public async Task<IEnumerable<VenueViewModel>> GetAllAsync()
    {
        var venues = await venueRepository.GetAllAsync();
        return venues.Select(v => new VenueViewModel
        {
            Id = v.Id,
            Name = v.Name,
            Address = v.Address,
            City = v.City,
            Capacity = v.Capacity,
            TotalSeats = v.TotalSeats,
            Description = v.Description,
            ImageUrl = v.ImageUrl,
            RowVersion = v.RowVersion
        });
    }

    public async Task<VenueViewModel?> GetByIdAsync(Guid id)
    {
        var venue = await venueRepository.GetByIdAsync(id);
        if (venue == null) return null;

        return new VenueViewModel
        {
            Id = venue.Id,
            Name = venue.Name,
            Address = venue.Address,
            City = venue.City,
            Capacity = venue.Capacity,
            TotalSeats = venue.TotalSeats,
            Description = venue.Description,
            ImageUrl = venue.ImageUrl,
            RowVersion = venue.RowVersion
        };
    }

    public async Task<VenueViewModel> CreateAsync(VenueCreateViewModel model)
    {
        var venue = new Venue
        {
            Name = model.Name,
            Address = model.Address,
            City = model.City,
            Capacity = model.Capacity,
            TotalSeats = model.TotalSeats,
            Description = model.Description
        };

        venueRepository.Add(venue);
        await unitOfWork.SaveChangesAsync();

        logger.LogInformation("Created new venue {VenueId} with name '{VenueName}'", venue.Id, venue.Name);

        return new VenueViewModel
        {
            Id = venue.Id,
            Name = venue.Name,
            Address = venue.Address,
            City = venue.City,
            Capacity = venue.Capacity,
            TotalSeats = venue.TotalSeats,
            Description = venue.Description,
            ImageUrl = venue.ImageUrl,
            RowVersion = venue.RowVersion
        };
    }

    public async Task<bool> UpdateAsync(VenueUpdateViewModel model)
    {
        var venue = await venueRepository.GetByIdTrackedAsync(model.Id);
        if (venue == null) return false;

        venue.Name = model.Name;
        venue.Address = model.Address;
        venue.City = model.City;
        venue.Capacity = model.Capacity;
        venue.TotalSeats = model.TotalSeats;
        venue.Description = model.Description;

        try
        {
            venueRepository.Update(venue, model.RowVersion);
            await unitOfWork.SaveChangesAsync();
            logger.LogInformation("Updated venue {VenueId} with name '{VenueName}'", venue.Id, venue.Name);
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException)
        {
            logger.LogWarning("User {UserId} attempted to update venue {VenueId} but it was modified by another user.", currentUser.UserId, venue.Id);
            throw new InvalidOperationException("The venue was modified by another user. Please refresh and try again.");
        }
        
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var venue = await venueRepository.GetByIdTrackedAsync(id);
        if (venue == null) return false;

        // Note: Optional check if events exist before deleting could be added here
        
        venueRepository.Delete(venue);
        await unitOfWork.SaveChangesAsync();

        logger.LogInformation("Deleted venue {VenueId} with name '{VenueName}'", venue.Id, venue.Name);

        return true;
    }

    public async Task<string> UploadImageAsync(Microsoft.AspNetCore.Http.IFormFile file, Guid venueId)
    {
        Guid userId = currentUser.UserId;
        string userIdString = userId.ToString();

        var venue = await venueRepository.GetByIdTrackedAsync(venueId);
        if (venue is null)
            throw new InvalidOperationException("Venue not found");

        var uploadResult = await storageService.UploadImageAsync(file, userIdString, "images_venues", 500, 500);
        if (string.IsNullOrEmpty(uploadResult))
        {
            throw new InvalidOperationException("File upload failed");
        }

        var ImgUrl = uploadResult;
        var oldImageUrl = venue.ImageUrl;

        venue.ImageUrl = ImgUrl;
        try
        {
            venueRepository.Update(venue, venue.RowVersion);
            await unitOfWork.SaveChangesAsync();
        }
        catch (Exception)
        {
            await storageService.DeleteFile(ImgUrl);
            throw new InvalidOperationException("Failed to update venue image in the database");
        }

        if (!string.IsNullOrEmpty(oldImageUrl))
        {
            await storageService.DeleteFile(oldImageUrl);
        }

        return ImgUrl;
    }

    public async Task<bool> DeleteImageAsync(Guid venueId)
    {
        var venue = await venueRepository.GetByIdTrackedAsync(venueId);
        if (venue == null)
            throw new InvalidOperationException("Venue not found");

        if (string.IsNullOrEmpty(venue.ImageUrl))
            return true;

        var imageUrl = venue.ImageUrl;
        venue.ImageUrl = null;

        try
        {
            venueRepository.Update(venue, venue.RowVersion);
            await unitOfWork.SaveChangesAsync();
            await storageService.DeleteFile(imageUrl);
            return true;
        }
        catch (Exception)
        {
            throw new InvalidOperationException("Failed to delete venue image");
        }
    }
}
