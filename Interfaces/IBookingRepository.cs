using MiniEventTicketing.Models;

namespace MiniEventTicketing.Interfaces;

public interface IBookingRepository
{
    /// <summary>Lấy TicketType theo Id (tracked) để kiểm tra và trừ AvailableSeats</summary>
    Task<TicketType?> GetTicketTypeTrackedAsync(Guid ticketTypeId);

    /// <summary>Thêm Booking + BookingItem trong cùng 1 transaction bên ngoài</summary>
    Task AddBookingAsync(Booking booking);

    /// <summary>Lấy Booking theo Id kèm Items và Event để hiển thị trang Success</summary>
    Task<Booking?> GetBookingWithDetailsAsync(Guid bookingId);

    // 
    Task<IEnumerable<BookingItem>> GetBookingItemsByEventIdAsync(Guid eventId);


}
