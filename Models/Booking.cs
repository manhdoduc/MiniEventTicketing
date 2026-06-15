using MiniEventTicketing.Enums;

namespace MiniEventTicketing.Models;

// Models/Booking.cs
public class Booking
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid EventId { get; set; }

    public string BookingCode { get; set; } = null!;  // EVT-A3F9B2
    public decimal TotalAmount { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.PendingPayment;

    public DateTime PaymentDeadline { get; set; }     // CreatedAt + 24h
    public DateTime? PaidAt { get; set; }
    public string? ShippingAddress { get; set; }

    // Navigation
    public ApplicationUser User { get; set; } = null!;
    public Event Event { get; set; } = null!;
    public ICollection<BookingItem> BookingItems { get; set; } = [];
}