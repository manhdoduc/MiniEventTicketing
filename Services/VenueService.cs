using MiniEventTicketing.Common;
using MiniEventTicketing.Common.Pagination;
using MiniEventTicketing.Interfaces;
using MiniEventTicketing.Models;
using MiniEventTicketing.ViewModels.Venue;
using Serilog;

namespace MiniEventTicketing.Services;

public class VenueService(IVenueRepository venueRepository, ICurrentUserService currentUser) : IVenueService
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

        await venueRepository.AddAsync(venue);

        Log.Information("Created new venue {VenueId} with name '{VenueName}'", venue.Id, venue.Name);

        return new VenueViewModel
        {
            Id = venue.Id,
            Name = venue.Name,
            Address = venue.Address,
            City = venue.City,
            Capacity = venue.Capacity,
            TotalSeats = venue.TotalSeats,
            Description = venue.Description,
            RowVersion = venue.RowVersion
        };
    }

    public async Task<bool> UpdateAsync(VenueUpdateViewModel model)
    {
        var venue = await venueRepository.GetByIdAsync(model.Id);
        if (venue == null) return false;

        venue.Name = model.Name;
        venue.Address = model.Address;
        venue.City = model.City;
        venue.Capacity = model.Capacity;
        venue.TotalSeats = model.TotalSeats;
        venue.Description = model.Description;
        venue.RowVersion = model.RowVersion;

        try
        {
            await venueRepository.UpdateAsync(venue);
            Log.Information("Updated venue {VenueId} with name '{VenueName}'", venue.Id, venue.Name);
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException)
        {
            Log.Warning("User {UserId} attempted to update venue {VenueId} but it was modified by another user.", currentUser.UserId, venue.Id);
            throw new InvalidOperationException("The venue was modified by another user. Please refresh and try again.");
        }
        
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var venue = await venueRepository.GetByIdAsync(id);
        if (venue == null) return false;

        // Note: Optional check if events exist before deleting could be added here
        
        await venueRepository.DeleteAsync(venue);

        Log.Information("Deleted venue {VenueId} with name '{VenueName}'", venue.Id, venue.Name);

        return true;
    }
}
