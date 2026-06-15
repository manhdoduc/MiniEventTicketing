using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Data;
using MiniEventTicketing.Interfaces;
using MiniEventTicketing.Models;

namespace MiniEventTicketing.Repositories;

public class BookingRepository(ApplicationDbContext context) : IBookingRepository
{
    public async Task<TicketType?> GetTicketTypeTrackedAsync(Guid ticketTypeId)
    {
        // Tracked (không AsNoTracking) để EF Core detect thay đổi AvailableSeats
        return await context.TicketTypes.FindAsync(ticketTypeId);
    }

    public async Task AddBookingAsync(Booking booking)
    {
        context.Bookings.Add(booking);
        await context.SaveChangesAsync();
    }

    public async Task<Booking?> GetBookingWithDetailsAsync(Guid bookingId)
    {
        return await context.Bookings
            .AsNoTracking()
            .Include(b => b.Event)
            .Include(b => b.BookingItems)
                .ThenInclude(bi => bi.TicketType)
            .FirstOrDefaultAsync(b => b.Id == bookingId);
    }
}
