using MiniEventTicketing.Enums;

namespace MiniEventTicketing.ViewModels.Booking;

public class EventBookingHistoryViewModel
{
    public string BookingCode { get; set; } = null!;
    public string CustomerName { get; set; } = null!;
    public string TicketTypeName { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal TotalAmount { get; set; }
    public BookingStatus Status { get; set; }
}
