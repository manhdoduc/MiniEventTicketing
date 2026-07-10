using System.ComponentModel.DataAnnotations;

namespace MiniEventTicketing.ViewModels.Event;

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
