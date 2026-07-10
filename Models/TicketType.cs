namespace MiniEventTicketing.Models;
public class TicketType : BaseEntity
{

    public Guid EventId { get; set; }  // FK → Event.Id
    public string Name { get; set; } = null!;       // "VIP", "Standard"
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int TotalSeats { get; set; }      // tổng số ghế (có thể thay đổi khi AdjustStock)
    public int AvailableSeats { get; set; }  // giảm khi booking
    public Event Event { get; set; } = null!;
    public ICollection<BookingItem> BookingItems { get; set; } = [];
}