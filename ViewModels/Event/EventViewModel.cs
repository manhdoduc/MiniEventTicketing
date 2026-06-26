using MiniEventTicketing.Enums;
using System.ComponentModel.DataAnnotations;

namespace MiniEventTicketing.ViewModels.Event;

public class EventViewModel
{
    public Guid Id { get; set; }

    [Display(Name = "Mã sự kiện")]
    public string EventCode { get; set; } = null!;

    [Display(Name = "Tiêu đề")]
    public string Title { get; set; } = null!;

    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    [Display(Name = "Banner")]
    public string? BannerUrl { get; set; }

    [Display(Name = "Ngày bắt đầu")]
    public DateTime StartDate { get; set; }

    [Display(Name = "Ngày kết thúc")]
    public DateTime EndDate { get; set; }

    [Display(Name = "Trạng thái")]
    public EventStatus Status { get; set; }

    // Venue info
    public Guid VenueId { get; set; }

    [Display(Name = "Địa điểm")]
    public string VenueName { get; set; } = null!;

    [Display(Name = "Thành phố")]
    public string VenueCity { get; set; } = null!;

    // Organizer info
    [Display(Name = "Ban tổ chức")]
    public string OrganizerName { get; set; } = null!;

    // Ticket types
    public IEnumerable<TicketTypeViewModel> TicketTypes { get; set; } = [];

    public byte[] RowVersion { get; set; } = [];
}

public class TicketTypeViewModel
{
    public Guid Id { get; set; }

    [Display(Name = "Loại vé")]
    public string Name { get; set; } = null!;

    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    [Display(Name = "Giá vé")]
    public decimal Price { get; set; }

    [Display(Name = "Tổng ghế")]
    public int TotalSeats { get; set; }

    [Display(Name = "Ghế còn lại")]
    public int AvailableSeats { get; set; }
}
