using MiniEventTicketing.ViewModels.Venue;

namespace MiniEventTicketing.Interfaces;

public interface IVenueService
{
    Task<IEnumerable<VenueViewModel>> GetAllAsync();
    Task<VenueViewModel?> GetByIdAsync(int id);
    Task<VenueViewModel> CreateAsync(VenueCreateViewModel model);
    Task<bool> UpdateAsync(VenueUpdateViewModel model);
    Task<bool> DeleteAsync(int id);
}
