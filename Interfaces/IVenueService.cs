using MiniEventTicketing.Common.Pagination;
using MiniEventTicketing.ViewModels.Venue;

namespace MiniEventTicketing.Interfaces;

public interface IVenueService
{
    Task<PageResult<VenueViewModel>> GetPagedAsync(PaginationParameters pagination);
    Task<IEnumerable<VenueViewModel>> GetAllAsync();
    Task<VenueViewModel?> GetByIdAsync(Guid id);
    Task<VenueViewModel> CreateAsync(VenueCreateViewModel model);
    Task<bool> UpdateAsync(VenueUpdateViewModel model);
    Task<bool> DeleteAsync(Guid id);
}
