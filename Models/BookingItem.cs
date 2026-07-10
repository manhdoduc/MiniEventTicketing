using System.ComponentModel;

namespace MiniEventTicketing.Models;
public class BookingItem : BaseEntity
{

    public Guid BookingId { get; set; }
    public Guid TicketTypeId { get; set; }

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }   // snapshot giá lúc đặt — không FK sang TicketType.Price

    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public decimal SubTotal => UnitPrice * Quantity;

    // Navigation
    public Booking Booking { get; set; } = null!;
    public TicketType TicketType { get; set; } = null!;
}