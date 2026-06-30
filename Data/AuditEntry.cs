using Microsoft.EntityFrameworkCore.ChangeTracking;
using MiniEventTicketing.Enums;
using MiniEventTicketing.Models;
using System.Text.Json;

namespace MiniEventTicketing.Data;

public class AuditEntry
{
    public AuditEntry(EntityEntry entry)
    {
        Entry = entry;
    }

    public EntityEntry Entry { get; }
    public Guid? UserId { get; set; }
    public string TableName { get; set; } = string.Empty;
    public Dictionary<string, object?> KeyValues { get; } = new();
    public Dictionary<string, object?> OldValues { get; } = new();
    public Dictionary<string, object?> NewValues { get; } = new();
    public AuditTypes AuditType { get; set; }
    public List<string> ChangedColumns { get; } = new();

    public AuditLog ToAuditLog()
    {
        var audit = new AuditLog
        {
            Type = AuditType,
            TableName = TableName,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = UserId,
            PrimaryKey = JsonSerializer.Serialize(KeyValues),
            OldValues = OldValues.Count == 0 ? null : JsonSerializer.Serialize(OldValues),
            NewValues = NewValues.Count == 0 ? null : JsonSerializer.Serialize(NewValues),
            AffectedColumns = ChangedColumns.Count == 0 ? null : JsonSerializer.Serialize(ChangedColumns)
        };
        return audit;
    }
}
