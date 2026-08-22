using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.Models;
using MiniEventTicketing.ViewModels.SecurityLog;

namespace MiniEventTicketing.Services;

public class SecurityLogService(
    ISecurityLogRepository securityLogRepository,
    UserManager<ApplicationUser> userManager) : ISecurityLogService
{
    public async Task<IEnumerable<SecurityLogViewModel>> GetFilteredAsync(Guid? userId, string? action, string? result, DateTime? fromDate, DateTime? toDate)
    {
        var logs = await securityLogRepository.GetFilteredAsync(userId, action, result, fromDate, toDate);
        
        // Tối ưu hóa truy vấn user (chỉ load những user có trong tập kết quả)
        var userIds = logs.Select(l => l.CreatedBy).OfType<Guid>().Distinct().ToList();
        var userDict = new Dictionary<Guid, string>();
        
        if (userIds.Any())
        {
            var users = await userManager.Users
                .Where(u => userIds.Contains(u.Id))
                .ToListAsync();

            foreach (var user in users)
            {
                userDict[user.Id] = user.FullName ?? user.Email ?? user.UserName ?? "Unknown User";
            }
        }

        return logs.Select(l => new SecurityLogViewModel
        {
            Id = l.Id,
            Action = l.Action,
            Result = l.Result,
            IpAddress = l.IpAddress,
            Details = l.Details,
            CreatedAt = l.CreatedAt,
            CreatedBy = l.CreatedBy,
            CreatedByName = l.CreatedBy.HasValue && userDict.TryGetValue(l.CreatedBy.Value, out var name) ? name : "System / Anonymous"
        });
    }

    public async Task LogAsync(string action, string result, string? details = null, Guid? userId = null, string? ipAddress = null)
    {
        var log = new SecurityLog
        {
            Id = Guid.NewGuid(),
            Action = action,
            Result = result,
            Details = details,
            IpAddress = ipAddress,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        await securityLogRepository.AddAsync(log);
    }
}
