using System.ComponentModel.DataAnnotations;

namespace MiniEventTicketing.ViewModels.Event;

public class TicketTypeCreateViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập tên loại vé")]
    [MaxLength(100)]
    [Display(Name = "Tên loại vé")]
    public string Name { get; set; } = null!;

    [Display(Name = "Mô tả loại vé")]
    [MaxLength(500)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập giá vé")]
    [Range(0, double.MaxValue, ErrorMessage = "Giá vé phải lớn hơn hoặc bằng 0")]
    [Display(Name = "Giá vé")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập số lượng ghế")]
    [Range(1, int.MaxValue, ErrorMessage = "Số lượng ghế phải lớn hơn 0")]
    [Display(Name = "Số lượng ghế")]
    public int TotalSeats { get; set; }
}
