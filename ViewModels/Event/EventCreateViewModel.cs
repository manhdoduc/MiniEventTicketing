using MiniEventTicketing.Enums;
using System.ComponentModel.DataAnnotations;

namespace MiniEventTicketing.ViewModels.Event;

public class EventCreateViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập tiêu đề")]
    [MaxLength(300)]
    [Display(Name = "Tiêu đề sự kiện")]
    public string Title { get; set; } = null!;

    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    [Display(Name = "URL Banner")]
    public string? BannerUrl { get; set; }

    [Display(Name = "URL Sơ đồ chỗ ngồi")]
    public string? SeatingMapUrl { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn địa điểm")]
    [Display(Name = "Địa điểm")]
    public Guid VenueId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập ngày bắt đầu")]
    [Display(Name = "Ngày bắt đầu")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập ngày kết thúc")]
    [Display(Name = "Ngày kết thúc")]
    public DateTime EndDate { get; set; }

    [Display(Name = "Trạng thái")]
    public EventStatus Status { get; set; } = EventStatus.Draft;

    public List<TicketTypeCreateViewModel> TicketTypes { get; set; } = [];

}
