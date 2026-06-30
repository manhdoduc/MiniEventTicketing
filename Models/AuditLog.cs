using MiniEventTicketing.Enums;
using MiniEventTicketing.Models.Interfaces;

namespace MiniEventTicketing.Models;

public class AuditLog : IEntity<Guid>, ICreationAudited
{
    public Guid Id { get; set; }
    public AuditTypes Type { get; set; }
    public string TableName { get; set; } = string.Empty;
    public string PrimaryKey { get; set; } = string.Empty;
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? AffectedColumns { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
}
