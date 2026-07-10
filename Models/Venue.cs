namespace MiniEventTicketing.Models;

public class Venue : BaseEntity
{

    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string City { get; set; } = null!;
    public int Capacity { get; set; }
    public int TotalSeats { get; set; }
    public string? Description { get; set; }
    
    public string? ImageUrl { get; set; }

    // Dùng cho Optimistic Concurrency
    public ICollection<Event> Events { get; set; } = [];
}