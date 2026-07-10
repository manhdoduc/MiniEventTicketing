using MiniEventTicketing.ViewModels.Event;

namespace MiniEventTicketing.Interfaces.Services;

public interface ITicketTypeService
{
    /// <summary>Lấy thông tin vé để hiển thị form AdjustStock</summary>
    Task<AdjustStockViewModel?> GetAdjustStockViewModelAsync(Guid ticketTypeId);

    /// <summary>Thực hiện thay đổi số lượng ghế (AdjustStock) và xử lý Concurrency</summary>
    Task<bool> AdjustStockAsync(AdjustStockViewModel model);
}
