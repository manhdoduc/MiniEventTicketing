using System.ComponentModel.DataAnnotations;

namespace MiniEventTicketing.ViewModels.Booking;

/// <summary>Form tạo đơn đặt vé — mỗi lần chọn 1 loại vé</summary>
public class BookingCreateViewModel
{
    [Required(ErrorMessage = "Vui lòng chọn sự kiện")]
    [Display(Name = "Sự kiện")]
    public Guid EventId { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn loại vé")]
    [Display(Name = "Loại vé")]
    public Guid TicketTypeId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập số lượng vé")]
    [Range(1, 10, ErrorMessage = "Số lượng vé từ 1 đến 10")]
    [Display(Name = "Số lượng")]
    public int Quantity { get; set; } = 1;

    [Display(Name = "Địa chỉ giao vé (nếu có)")]
    public string? ShippingAddress { get; set; }

}
