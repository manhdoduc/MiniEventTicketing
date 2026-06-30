using System.ComponentModel.DataAnnotations;
using MiniEventTicketing.Models.Interfaces;

namespace MiniEventTicketing.Models;

public abstract class BaseEntity : IEntity<Guid>, ICreationAudited, IModificationAudited, ISoftDelete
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
