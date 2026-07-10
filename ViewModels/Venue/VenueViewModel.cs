using System.ComponentModel.DataAnnotations;

namespace MiniEventTicketing.ViewModels.Venue;

public class VenueViewModel
{
    public Guid Id { get; set; }

    [Display(Name = "Tên địa điểm")]
    public string Name { get; set; } = null!;

    [Display(Name = "Địa chỉ")]
    public string Address { get; set; } = null!;

    [Display(Name = "Thành phố")]
    public string City { get; set; } = null!;

    [Display(Name = "Sức chứa")]
    public int Capacity { get; set; }

    [Display(Name = "Tổng số ghế")]
    public int TotalSeats { get; set; }

    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    [Display(Name = "Ảnh địa điểm")]
    public string? ImageUrl { get; set; }

    public byte[] RowVersion { get; set; } = [];
}
