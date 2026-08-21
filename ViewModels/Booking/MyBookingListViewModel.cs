using MiniEventTicketing.Enums;
using System.ComponentModel.DataAnnotations;

namespace MiniEventTicketing.ViewModels.Booking;

public class MyBookingListViewModel
{
    public Guid Id { get; set; }

    [Display(Name = "Mã đặt vé")]
    public string BookingCode { get; set; } = null!;

    [Display(Name = "Sự kiện")]
    public string EventTitle { get; set; } = null!;

    public string? EventBannerUrl { get; set; }

    [Display(Name = "Địa điểm")]
    public string VenueName { get; set; } = null!;

    [Display(Name = "Thời gian diễn ra")]
    public DateTime EventStartDate { get; set; }

    [Display(Name = "Tổng tiền")]
    public decimal TotalAmount { get; set; }

    [Display(Name = "Trạng thái")]
    public BookingStatus Status { get; set; }

    [Display(Name = "Hạn thanh toán")]
    public DateTime PaymentDeadline { get; set; }

    [Display(Name = "Thời gian đặt")]
    public DateTime CreatedAt { get; set; }

    public List<string> TicketSummary { get; set; } = [];
}
