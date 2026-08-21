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

    [Display(Name = "Thời gian thanh toán")]
    public DateTime? PaidAt { get; set; }

    [Display(Name = "Thời gian đặt")]
    public DateTime CreatedAt { get; set; }

    [Display(Name = "Địa chỉ nhận vé/liên hệ")]
    public string? ShippingAddress { get; set; }

    [Display(Name = "Địa điểm")]
    public string VenueName { get; set; } = string.Empty;

    [Display(Name = "Địa chỉ tổ chức")]
    public string VenueAddress { get; set; } = string.Empty;

    [Display(Name = "Thời gian diễn ra")]
    public DateTime EventStartDate { get; set; }

    public string? EventBannerUrl { get; set; }

    public string? QrCodeDataUrl { get; set; }

    public bool CanPay => Status == BookingStatus.PendingPayment && DateTime.UtcNow <= PaymentDeadline;
    public bool CanCancel => Status == BookingStatus.PendingPayment;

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

