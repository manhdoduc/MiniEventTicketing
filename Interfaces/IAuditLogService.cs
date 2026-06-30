using MiniEventTicketing.Enums;
using MiniEventTicketing.ViewModels.AuditLog;

namespace MiniEventTicketing.Interfaces;

public interface IAuditLogService
{
    Task<IEnumerable<AuditLogViewModel>> GetFilteredAsync(AuditTypes? type, DateTime? fromDate, DateTime? toDate);
    Task<AuditLogViewModel?> GetByIdAsync(Guid id);
}
