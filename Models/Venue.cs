namespace MiniEventTicketing.Models;

public class Venue 
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string City { get; set; } = null!;
    public int Capacity { get; set; }
    public int TotalSeats { get; set; }
    public string? Description { get; set; }

    // Navigation
    public ICollection<Event> Events { get; set; } = [];
}