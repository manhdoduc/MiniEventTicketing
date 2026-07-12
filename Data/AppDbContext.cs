using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Data.Configurations;
using MiniEventTicketing.Enums;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.Models;

namespace MiniEventTicketing.Data;

// Data/ApplicationDbContext.cs
public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    private readonly ICurrentUserService _currentUserService;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ICurrentUserService currentUserService)
        : base(options)
    {
        _currentUserService = currentUserService;
    }

    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<TicketType> TicketTypes => Set<TicketType>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingItem> BookingItems => Set<BookingItem>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<SecurityLog> SecurityLogs => Set<SecurityLog>();

    public override int SaveChanges()
    {
        UpdateAuditFields();
        ProcessAuditLogs();
        return base.SaveChanges();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateAuditFields();
        ProcessAuditLogs();
        return await base.SaveChangesAsync(cancellationToken);
    }

    private void ProcessAuditLogs()
    {
        ChangeTracker.DetectChanges();
        var auditEntries = new List<AuditEntry>();
        var userId = _currentUserService.UserId == Guid.Empty ? null : (Guid?)_currentUserService.UserId;

        foreach (var entry in ChangeTracker.Entries())
        {
            // bỏ qua AuditLog và SecurityLog (chính các bảng log) hoặc entity không thay đổi
            if (entry.Entity is AuditLog || entry.Entity is SecurityLog || entry.State == EntityState.Detached || entry.State == EntityState.Unchanged)
                continue;

            var auditEntry = new AuditEntry(entry)
            {
                TableName = entry.Metadata.GetTableName() ?? entry.Entity.GetType().Name,
                UserId = userId
            };

            foreach (var property in entry.Properties)
            {
                // bỏ qua các property tạm thời
                if (property.IsTemporary) continue;

                string propertyName = property.Metadata.Name;
                if (property.Metadata.IsPrimaryKey())
                {
                    auditEntry.KeyValues[propertyName] = property.CurrentValue;
                }

                switch (entry.State)
                {
                    case EntityState.Added:
                        auditEntry.AuditType = MiniEventTicketing.Enums.AuditTypes.Created;
                        auditEntry.NewValues[propertyName] = property.CurrentValue;
                        break;

                    case EntityState.Deleted:
                        auditEntry.AuditType = MiniEventTicketing.Enums.AuditTypes.Deleted;
                        auditEntry.OldValues[propertyName] = property.OriginalValue;
                        break;

                    case EntityState.Modified:
                        if (property.IsModified)
                        {
                            auditEntry.ChangedColumns.Add(propertyName);
                            auditEntry.OldValues[propertyName] = property.OriginalValue;
                            auditEntry.NewValues[propertyName] = property.CurrentValue;
                        }
                        break;
                }
            }

            if (entry.State == EntityState.Modified)
            {
                if (auditEntry.ChangedColumns.Contains("IsDeleted"))
                {
                    // Chỉ phân loại DeletedSoft/Restored khi IsDeleted thực sự thay đổi.
                    // context.Update() trên entity đã tracked mark TẤT CẢ property là Modified,
                    // kể cả IsDeleted = false (không đổi) → dễ nhầm thành "Restored".
                    var oldIsDeleted = auditEntry.OldValues.TryGetValue("IsDeleted", out var oldVal)
                                       && oldVal is bool ob && ob;
                    var newIsDeleted = auditEntry.NewValues.TryGetValue("IsDeleted", out var newVal)
                                       && newVal is bool nb && nb;

                    if (oldIsDeleted == newIsDeleted)
                    {
                        // IsDeleted không thực sự thay đổi → đây là Update bình thường
                        auditEntry.AuditType = AuditTypes.Updated;
                    }
                    else
                    {
                        auditEntry.AuditType = newIsDeleted ? AuditTypes.DeletedSoft : AuditTypes.Restored;
                    }
                }
                else
                {
                    auditEntry.AuditType = AuditTypes.Updated;
                }
            }

            auditEntries.Add(auditEntry);
        }

        foreach (var auditEntry in auditEntries)
        {
            AuditLogs.Add(auditEntry.ToAuditLog());
        }
    }

    private void UpdateAuditFields()
    {
        var entries = ChangeTracker.Entries();
        foreach (var entry in entries)
        {
            // SecurityLog tự quản lý CreatedAt/CreatedBy, không cần auto-fill
            if (entry.Entity is SecurityLog) continue;

            if (entry.Entity is Models.Interfaces.ICreationAudited creationAudited)
            {
                if (entry.State == EntityState.Added)
                {
                    creationAudited.CreatedAt = DateTime.UtcNow;
                    if (_currentUserService.UserId != Guid.Empty)
                        creationAudited.CreatedBy = _currentUserService.UserId;
                }
            }
            
            if (entry.Entity is Models.Interfaces.IModificationAudited modificationAudited)
            {
                if (entry.State == EntityState.Modified)
                {
                    modificationAudited.UpdatedAt = DateTime.UtcNow;
                    if (_currentUserService.UserId != Guid.Empty)
                        modificationAudited.UpdatedBy = _currentUserService.UserId;
                }
            }
            
            if (entry.Entity is Models.Interfaces.ISoftDelete softDelete)
            {
                if (entry.State == EntityState.Deleted)
                {
                    if (!softDelete.IsDeleted) // intercept soft delete
                    {
                        entry.State = EntityState.Modified;
                        softDelete.IsDeleted = true;
                        softDelete.DeletedAt = DateTime.UtcNow;
                        if (_currentUserService.UserId != Guid.Empty)
                            softDelete.DeletedBy = _currentUserService.UserId;
                    }
                }
            }
        }
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfiguration(new EventConfiguration());
        builder.ApplyConfiguration(new BookingConfiguration());
        builder.ApplyConfiguration(new TicketTypeConfiguration());
        builder.ApplyConfiguration(new BookingItemConfiguration());
        builder.ApplyConfiguration(new RoleConfiguration());

        builder.Entity<Venue>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<Event>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<TicketType>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<Booking>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<BookingItem>().HasQueryFilter(e => !e.IsDeleted);
    }
}
