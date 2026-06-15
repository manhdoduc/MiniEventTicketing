using MiniEventTicketing.Enums;
using System.Net.Sockets;

namespace MiniEventTicketing.Models;

public class Event
{
    public Guid Id { get; set; }
    public string EventCode { get; set; } = null!;  // EVT-2024-001
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public string? BannerUrl { get; set; }
    public string? SeatingMapUrl { get; set; }

    public Guid VenueId { get; set; }
    public Guid OrganizerId { get; set; }  // FK → AspNetUsers.Id (Guid)

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public EventStatus Status { get; set; } = EventStatus.Draft;


    // Navigation
    public Venue Venue { get; set; } = null!;
    public ApplicationUser Organizer { get; set; } = null!;
    public ICollection<TicketType> TicketTypes { get; set; } = [];
    public ICollection<Booking> Bookings { get; set; } = [];
}