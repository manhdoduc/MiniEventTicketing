using MiniEventTicketing.Enums;
using System.ComponentModel.DataAnnotations;

namespace MiniEventTicketing.ViewModels.AuditLog;

public class AuditLogViewModel
{
    public Guid Id { get; set; }
    
    [Display(Name = "Action")]
    public AuditTypes Type { get; set; }
    
    [Display(Name = "Table Name")]
    public string TableName { get; set; } = string.Empty;
    
    [Display(Name = "Primary Key")]
    public string PrimaryKey { get; set; } = string.Empty;
    
    [Display(Name = "Old Values")]
    public string? OldValues { get; set; }
    
    [Display(Name = "New Values")]
    public string? NewValues { get; set; }
    
    [Display(Name = "Affected Columns")]
    public string? AffectedColumns { get; set; }
    
    [Display(Name = "Created At")]
    public DateTime CreatedAt { get; set; }
    
    public Guid? CreatedBy { get; set; }
    
    [Display(Name = "User Name")]
    public string? CreatedByName { get; set; }
}
