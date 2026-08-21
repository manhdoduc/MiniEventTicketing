using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Data;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.Models;

namespace MiniEventTicketing.Repositories;

public class BookingRepository(ApplicationDbContext context) : IBookingRepository
{
    public async Task<TicketType?> GetTicketTypeInfoAsync(Guid ticketTypeId)
    {
        // No-tracking: chỉ đọc thông tin (giá, tên) để tạo Booking
        // IgnoreQueryFilters: bỏ qua global filter IsDeleted để tìm chính xác theo ID
        return await context.TicketTypes
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == ticketTypeId && !t.IsDeleted);
    }

    public async Task<int> ReserveSeatsAsync(Guid ticketTypeId, int quantity)
    {
        // Atomic UPDATE: SQL Server tự lock row trong quá trình UPDATE.
        // Điều kiện WHERE AvailableSeats >= @quantity đảm bảo không bao giờ oversell.
        // Nếu 2 requests đồng thời: request đầu tiên UPDATE thành công,
        // request thứ hai đọc AvailableSeats mới (đã bị trừ) → WHERE fail → 0 rows affected.
        return await context.Database.ExecuteSqlInterpolatedAsync(
            $@"UPDATE TicketTypes 
               SET AvailableSeats = AvailableSeats - {quantity}
               WHERE Id = {ticketTypeId} 
                 AND AvailableSeats >= {quantity} 
                 AND IsDeleted = 0");
    }

    public void AddBooking(Booking booking)
    {
        context.Bookings.Add(booking);
    }

    public async Task<Booking?> GetBookingWithDetailsAsync(Guid bookingId)
    {
        return await context.Bookings
            .AsNoTracking()
            .Include(b => b.Event)
                .ThenInclude(e => e.Venue)
            .Include(b => b.BookingItems)
                .ThenInclude(bi => bi.TicketType)
            .FirstOrDefaultAsync(b => b.Id == bookingId);
    }

    public async Task<IEnumerable<BookingItem>> GetBookingItemsByEventIdAsync(Guid eventId)
    {
        return await context.BookingItems
            .AsNoTracking()
            .Include(bi => bi.Booking)
                .ThenInclude(b => b.User)   // để lấy tên khách hàng
            .Include(bi => bi.TicketType)
            .Where(bi => bi.TicketType.EventId == eventId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Booking>> GetBookingsByUserIdAsync(Guid userId)
    {
        return await context.Bookings
            .AsNoTracking()
            .Include(b => b.Event)
                .ThenInclude(e => e.Venue)
            .Include(b => b.BookingItems)
                .ThenInclude(bi => bi.TicketType)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<Booking?> GetBookingForUpdateAsync(Guid bookingId)
    {
        return await context.Bookings
            .Include(b => b.BookingItems)
            .FirstOrDefaultAsync(b => b.Id == bookingId);
    }

    public async Task<int> ReleaseSeatsAsync(Guid ticketTypeId, int quantity)
    {
        return await context.Database.ExecuteSqlInterpolatedAsync(
            $@"UPDATE TicketTypes 
               SET AvailableSeats = AvailableSeats + {quantity}
               WHERE Id = {ticketTypeId} 
                 AND IsDeleted = 0");
    }

    public async Task<List<Booking>> GetExpiredPendingBookingsAsync()
    {
        return await context.Bookings
            .Include(b => b.BookingItems)
            .Where(b => b.Status == Enums.BookingStatus.PendingPayment && b.PaymentDeadline <= DateTime.UtcNow)
            .ToListAsync();
    }
}
