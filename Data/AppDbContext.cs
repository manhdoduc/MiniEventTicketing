using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Data.Configurations;
using MiniEventTicketing.Models;
using System.Reflection.Emit;

using MiniEventTicketing.Interfaces;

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

    public override int SaveChanges()
    {
        UpdateAuditFields();
        return base.SaveChanges();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateAuditFields();
        return await base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateAuditFields()
    {
        var entries = ChangeTracker.Entries<BaseEntity>();
        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    if (_currentUserService.UserId != Guid.Empty)
                        entry.Entity.CreatedBy = _currentUserService.UserId;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    if (_currentUserService.UserId != Guid.Empty)
                        entry.Entity.UpdatedBy = _currentUserService.UserId;
                    break;
                case EntityState.Deleted:
                    if (!entry.Entity.IsDeleted) // intercept soft delete
                    {
                        entry.State = EntityState.Modified;
                        entry.Entity.IsDeleted = true;
                        entry.Entity.DeletedAt = DateTime.UtcNow;
                        if (_currentUserService.UserId != Guid.Empty)
                            entry.Entity.DeletedBy = _currentUserService.UserId;
                    }
                    break;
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

        //builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        // This will automatically apply all configurations in the assembly, but we are applying them manually above for clarity.
    }
}