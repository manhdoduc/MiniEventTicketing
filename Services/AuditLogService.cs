using Microsoft.AspNetCore.Identity;
using MiniEventTicketing.Enums;
using MiniEventTicketing.Interfaces;
using MiniEventTicketing.Models;
using MiniEventTicketing.ViewModels.AuditLog;

namespace MiniEventTicketing.Services;

public class AuditLogService(
    IAuditLogRepository auditLogRepository,
    UserManager<ApplicationUser> userManager) : IAuditLogService
{
    public async Task<IEnumerable<AuditLogViewModel>> GetFilteredAsync(AuditTypes? type, DateTime? fromDate, DateTime? toDate)
    {
        var logs = await auditLogRepository.GetFilteredAsync(type, fromDate, toDate);
        
        // Optimize by fetching all unique user ids
        var userIds = logs.Select(l => l.CreatedBy).OfType<Guid>().Distinct().ToList();
        var userDict = new Dictionary<Guid, string>();
        
        foreach (var userId in userIds)
        {
            var user = await userManager.FindByIdAsync(userId.ToString());
            if (user != null)
            {
                userDict[userId] = user.FullName ?? user.Email ?? user.UserName ?? "Unknown User";
            }
        }

        return logs.Select(l => new AuditLogViewModel
        {
            Id = l.Id,
            Type = l.Type,
            TableName = l.TableName,
            PrimaryKey = l.PrimaryKey,
            OldValues = l.OldValues,
            NewValues = l.NewValues,
            AffectedColumns = l.AffectedColumns,
            CreatedAt = l.CreatedAt,
            CreatedBy = l.CreatedBy,
            CreatedByName = l.CreatedBy.HasValue && userDict.TryGetValue(l.CreatedBy.Value, out var name) ? name : "System / Unknown"
        });
    }

    public async Task<AuditLogViewModel?> GetByIdAsync(Guid id)
    {
        var log = await auditLogRepository.GetByIdAsync(id);
        if (log == null) return null;

        string? createdByName = "System / Unknown";
        if (log.CreatedBy.HasValue)
        {
            var user = await userManager.FindByIdAsync(log.CreatedBy.Value.ToString());
            if (user != null)
            {
                createdByName = user.FullName ?? user.Email ?? user.UserName ?? "Unknown User";
            }
        }

        return new AuditLogViewModel
        {
            Id = log.Id,
            Type = log.Type,
            TableName = log.TableName,
            PrimaryKey = log.PrimaryKey,
            OldValues = log.OldValues,
            NewValues = log.NewValues,
            AffectedColumns = log.AffectedColumns,
            CreatedAt = log.CreatedAt,
            CreatedBy = log.CreatedBy,
            CreatedByName = createdByName
        };
    }
}
