using MiniEventTicketing.Enums;
using System.Net.Sockets;

namespace MiniEventTicketing.Models;

public class Event
{
    public int Id { get; set; }
    public string EventCode { get; set; } = null!;  // EVT-2024-001
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public string? BannerUrl { get; set; }
    public string? SeatingMapUrl { get; set; }

    public int VenueId { get; set; }
    public string OrganizerId { get; set; } = null!;  // FK → AspNetUsers.Id (string)

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public EventStatus Status { get; set; } = EventStatus.Draft;


    // Navigation
    public Venue Venue { get; set; } = null!;
    public ApplicationUser Organizer { get; set; } = null!;
    public ICollection<TicketType> TicketTypes { get; set; } = [];
    public ICollection<Booking> Bookings { get; set; } = [];
}