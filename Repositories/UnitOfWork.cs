using Microsoft.EntityFrameworkCore.Storage;
using MiniEventTicketing.Data;
using MiniEventTicketing.Interfaces.Repositories;

namespace MiniEventTicketing.Repositories;

public class UnitOfWork(ApplicationDbContext context) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        return await context.Database.BeginTransactionAsync(cancellationToken);
    }

    public void Dispose()
    {
        context.Dispose();
    }
}
