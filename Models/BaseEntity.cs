using System.ComponentModel.DataAnnotations;

namespace MiniEventTicketing.Models;

public abstract class BaseEntity
{
    public Guid Id { get; set; }
    
    // Audit Fields
    public DateTime CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    
    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }
    
    // Soft Delete
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedBy { get; set; }

    // Concurrency Token
    [Timestamp]
    public byte[] RowVersion { get; set; } = [];
}
