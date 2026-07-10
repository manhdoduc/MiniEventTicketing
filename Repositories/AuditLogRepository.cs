using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Data;
using MiniEventTicketing.Enums;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.Models;

namespace MiniEventTicketing.Repositories;

public class AuditLogRepository(ApplicationDbContext context) : IAuditLogRepository
{
    public async Task<IEnumerable<AuditLog>> GetFilteredAsync(AuditTypes? type, DateTime? fromDate, DateTime? toDate)
    {
        var query = context.AuditLogs.AsNoTracking().AsQueryable();

        if (type.HasValue)
        {
            query = query.Where(a => a.Type == type.Value);
        }

        if (fromDate.HasValue)
        {
            query = query.Where(a => a.CreatedAt >= fromDate.Value.Date);
        }

        if (toDate.HasValue)
        {
            // Include the whole day of toDate
            var toDateEnd = toDate.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(a => a.CreatedAt <= toDateEnd);
        }

        return await query.OrderByDescending(a => a.CreatedAt).ToListAsync();
    }

    public async Task<AuditLog?> GetByIdAsync(Guid id)
    {
        return await context.AuditLogs.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
    }
}
