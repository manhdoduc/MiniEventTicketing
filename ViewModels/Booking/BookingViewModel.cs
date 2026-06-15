using MiniEventTicketing.Enums;
using System.ComponentModel.DataAnnotations;

namespace MiniEventTicketing.ViewModels.Booking;

/// <summary>ViewModel hiển thị thông tin đơn đặt vé</summary>
public class BookingViewModel
{
    public Guid Id { get; set; }

    [Display(Name = "Mã đặt vé")]
    public string BookingCode { get; set; } = null!;

    [Display(Name = "Sự kiện")]
    public string EventTitle { get; set; } = null!;

    [Display(Name = "Tổng tiền")]
    public decimal TotalAmount { get; set; }

    [Display(Name = "Trạng thái")]
    public BookingStatus Status { get; set; }

    [Display(Name = "Thời hạn thanh toán")]
    public DateTime PaymentDeadline { get; set; }

    public List<BookingItemViewModel> Items { get; set; } = [];
}

public class BookingItemViewModel
{
    [Display(Name = "Loại vé")]
    public string TicketTypeName { get; set; } = null!;

    [Display(Name = "Đơn giá")]
    public decimal UnitPrice { get; set; }

    [Display(Name = "Số lượng")]
    public int Quantity { get; set; }

    [Display(Name = "Thành tiền")]
    public decimal SubTotal => UnitPrice * Quantity;
}

