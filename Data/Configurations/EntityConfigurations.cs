using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniEventTicketing.Models;

namespace MiniEventTicketing.Data.Configurations;

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.HasIndex(e => e.EventCode)
               .IsUnique();

        builder.HasOne(e => e.Organizer)
               .WithMany(u => u.OrganizedEvents)
               .HasForeignKey(e => e.OrganizerId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasIndex(b => b.BookingCode)
               .IsUnique();

        builder.Property(b => b.TotalAmount)
               .HasColumnType("decimal(18,2)");

        builder.HasOne(b => b.User)
               .WithMany(u => u.Bookings)
               .HasForeignKey(b => b.UserId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class TicketTypeConfiguration : IEntityTypeConfiguration<TicketType>
{
    public void Configure(EntityTypeBuilder<TicketType> builder)
    {
        builder.Property(t => t.Price)
               .HasColumnType("decimal(18,2)");
    }
}

public class BookingItemConfiguration : IEntityTypeConfiguration<BookingItem>
{
    public void Configure(EntityTypeBuilder<BookingItem> builder)
    {
        builder.Property(bi => bi.UnitPrice)
               .HasColumnType("decimal(18,2)");

        // Fix: SQL Server không cho phép multiple cascade paths
        // BookingItem có 2 FK cascade: Booking và TicketType → phải đổi 1 cái sang NoAction
        builder.HasOne(bi => bi.TicketType)
               .WithMany(t => t.BookingItems)
               .HasForeignKey(bi => bi.TicketTypeId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

