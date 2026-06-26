using System.ComponentModel.DataAnnotations;

namespace MiniEventTicketing.ViewModels.Event;

public class AdjustStockViewModel
{
    public Guid TicketTypeId { get; set; }
    public Guid EventId { get; set; }

    [Display(Name = "Sự kiện")]
    public string EventTitle { get; set; } = null!;

    [Display(Name = "Loại vé")]
    public string TicketTypeName { get; set; } = null!;

    [Display(Name = "Tổng số ghế hiện tại")]
    public int CurrentTotalSeats { get; set; }

    [Display(Name = "Số ghế khả dụng hiện tại")]
    public int CurrentAvailableSeats { get; set; }

    [Display(Name = "Số lượng điều chỉnh (+/-)")]
    [Required(ErrorMessage = "Vui lòng nhập số lượng thay đổi.")]
    public int AdjustAmount { get; set; }

    public byte[] RowVersion { get; set; } = [];
}
