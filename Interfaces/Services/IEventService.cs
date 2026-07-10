using MiniEventTicketing.Common.fillter;
using MiniEventTicketing.Common.Pagination;
using MiniEventTicketing.ViewModels.Event;

namespace MiniEventTicketing.Interfaces.Services;

public interface IEventService
{
    Task<PageResult<EventViewModel>> GetPagedAsync(PaginationParameters pagination);
    /// <summary>Lấy danh sách tất cả events kèm Venue và TicketTypes</summary>
    Task<IEnumerable<EventViewModel>> GetAllAsync();

    /// <summary>Lấy chi tiết event theo Id, trả về null nếu không tồn tại</summary>
    Task<EventViewModel?> GetByIdAsync(Guid id);

    /// <summary>Tạo event mới, tự sinh EventCode</summary>
    Task<EventViewModel> CreateAsync(EventCreateViewModel model);

    /// <summary>Cập nhật event, trả về false nếu không tìm thấy</summary>
    Task<bool> UpdateAsync(EventUpdateViewModel model);

    /// <summary>Xóa event, trả về false nếu không tìm thấy</summary>
    Task<bool> DeleteAsync(Guid id);

    /// <summary>Tìm kiếm event theo điều kiện</summary>
    Task<PageResult<EventViewModel>> SearchAsync(EventSearch request);

    Task<string> UploadBannerAsync(IFormFile file, Guid eventId);
    Task<string> GetImageUrlAsync(Guid eventId);
    Task<bool> DeleteImageAsync(Guid eventId);
}
