using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Data;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Models;

namespace MiniEventTicketing.Repositories;

public class SecurityLogRepository(ApplicationDbContext context) : ISecurityLogRepository
{
    public async Task<IEnumerable<SecurityLog>> GetFilteredAsync(Guid? userId, string? action, string? result, DateTime? fromDate, DateTime? toDate)
    {
        // Sử dụng AsNoTracking cho các truy vấn Read-only
        var query = context.SecurityLogs.AsNoTracking().AsQueryable();

        if (userId.HasValue)
        {
            query = query.Where(s => s.CreatedBy == userId.Value);
        }

        if (!string.IsNullOrEmpty(action))
        {
            query = query.Where(s => s.Action == action);
        }

        if (!string.IsNullOrEmpty(result))
        {
            query = query.Where(s => s.Result == result);
        }

        if (fromDate.HasValue)
        {
            query = query.Where(s => s.CreatedAt >= fromDate.Value.Date);
        }

        if (toDate.HasValue)
        {
            var toDateEnd = toDate.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(s => s.CreatedAt <= toDateEnd);
        }

        return await query.OrderByDescending(s => s.CreatedAt).ToListAsync();
    }

    public async Task<SecurityLog?> GetByIdAsync(Guid id)
    {
        return await context.SecurityLogs.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task AddAsync(SecurityLog log)
    {
        await context.SecurityLogs.AddAsync(log);
        await context.SaveChangesAsync();
    }
}
