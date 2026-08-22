using MiniEventTicketing.Models;

namespace MiniEventTicketing.Interfaces.Repositories;

public interface ISecurityLogRepository
{
    Task<IEnumerable<SecurityLog>> GetFilteredAsync(Guid? userId, string? action, string? result, DateTime? fromDate, DateTime? toDate);
    Task<SecurityLog?> GetByIdAsync(Guid id);
    Task AddAsync(SecurityLog log);
}
