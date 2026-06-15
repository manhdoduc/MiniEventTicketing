namespace MiniEventTicketing.Models;
public class TicketType 
{
    public Guid Id { get; set; }
    public Guid EventId { get; set; }

    public string Name { get; set; } = null!;       // "VIP", "Standard"
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int TotalSeats { get; set; }      // tổng ghế ban đầu (bất biến)
    public int AvailableSeats { get; set; }  // giảm khi booking

    // Navigation
    public Event Event { get; set; } = null!;
    public ICollection<BookingItem> BookingItems { get; set; } = [];
}