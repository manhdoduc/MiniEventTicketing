using MiniEventTicketing.ViewModels.SecurityLog;

namespace MiniEventTicketing.Interfaces.Services;

public interface ISecurityLogService
{
    Task<IEnumerable<SecurityLogViewModel>> GetFilteredAsync(Guid? userId, string? action, string? result, DateTime? fromDate, DateTime? toDate);
    Task LogAsync(string action, string result, string? details = null, Guid? userId = null, string? ipAddress = null);
}
