using MiniEventTicketing.Enums;

namespace MiniEventTicketing.ViewModels.AuditLog;

public class AuditLogFilterViewModel
{
    public AuditTypes? Type { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    
    // Additional property to hold the data list so the view can just use one viewmodel
    public IEnumerable<AuditLogViewModel> Logs { get; set; } = new List<AuditLogViewModel>();
}
