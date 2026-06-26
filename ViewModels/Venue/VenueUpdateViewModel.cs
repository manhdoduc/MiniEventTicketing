using System.ComponentModel.DataAnnotations;

namespace MiniEventTicketing.ViewModels.Venue;

public class VenueUpdateViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên địa điểm")]
    [MaxLength(200)]
    [Display(Name = "Tên địa điểm")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
    [Display(Name = "Địa chỉ")]
    public string Address { get; set; } = null!;

    [Required(ErrorMessage = "Vui lòng nhập thành phố")]
    [Display(Name = "Thành phố")]
    public string City { get; set; } = null!;

    [Required(ErrorMessage = "Vui lòng nhập sức chứa")]
    [Range(1, int.MaxValue, ErrorMessage = "Sức chứa phải lớn hơn 0")]
    [Display(Name = "Sức chứa")]
    public int Capacity { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tổng số ghế")]
    [Range(1, int.MaxValue, ErrorMessage = "Tổng số ghế phải lớn hơn 0")]
    [Display(Name = "Tổng số ghế")]
    public int TotalSeats { get; set; }

    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    public byte[] RowVersion { get; set; } = [];

}
