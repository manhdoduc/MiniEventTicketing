using MiniEventTicketing.ViewModels.SecurityLog;

namespace MiniEventTicketing.Interfaces.Services;

public interface ISecurityLogService
{
    Task<IEnumerable<SecurityLogViewModel>> GetFilteredAsync(Guid? userId, string? action, string? result, DateTime? fromDate, DateTime? toDate);
}
