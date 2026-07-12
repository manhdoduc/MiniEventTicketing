using MiniEventTicketing.Models.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace MiniEventTicketing.Models;

public class SecurityLog : IEntity<Guid>, ICreationAudited
{
    public Guid Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Action { get; set; } = string.Empty; // e.g., "AccessDenied", "SensitiveOp", "UploadRejected"

    [Required]
    [MaxLength(50)]
    public string Result { get; set; } = string.Empty; // e.g., "Failed", "Success"

    [MaxLength(50)]
    public string? IpAddress { get; set; }

    public string? Details { get; set; } // JSON or text

    public DateTime CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
}
