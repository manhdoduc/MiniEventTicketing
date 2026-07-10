using System.ComponentModel.DataAnnotations;

namespace MiniEventTicketing.ViewModels.Shared;

public class UploadImageDto
{
    [Required(ErrorMessage = "Vui lòng chọn ảnh")]
    public required IFormFile File { get; set; }
}
