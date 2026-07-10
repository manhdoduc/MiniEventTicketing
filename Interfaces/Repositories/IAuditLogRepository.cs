using MiniEventTicketing.Enums;
using MiniEventTicketing.Models;

namespace MiniEventTicketing.Interfaces.Repositories;

public interface IAuditLogRepository
{
    Task<IEnumerable<AuditLog>> GetFilteredAsync(AuditTypes? type, DateTime? fromDate, DateTime? toDate);
    Task<AuditLog?> GetByIdAsync(Guid id);
}
