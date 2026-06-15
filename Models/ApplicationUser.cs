using Microsoft.AspNetCore.Identity;

namespace MiniEventTicketing.Models;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = null!;

    // Navigation
    public ICollection<Event> OrganizedEvents { get; set; } = [];
    public ICollection<Booking> Bookings { get; set; } = [];
}
