using MiniEventTicketing.Models;

namespace MiniEventTicketing.Interfaces.Repositories;

public interface IBookingRepository
{
    /// <summary>Lấy thông tin TicketType (no-tracking, chỉ đọc giá và tên)</summary>
    Task<TicketType?> GetTicketTypeInfoAsync(Guid ticketTypeId);

    /// <summary>
    /// Atomic seat reservation bằng SQL UPDATE.
    /// Trừ AvailableSeats trực tiếp trong DB với điều kiện AvailableSeats >= quantity.
    /// Trả về số rows affected (0 = không đủ ghế, 1 = thành công).
    /// </summary>
    Task<int> ReserveSeatsAsync(Guid ticketTypeId, int quantity);

    /// <summary>Thêm Booking + BookingItem trong cùng 1 transaction bên ngoài</summary>
    void AddBooking(Booking booking);

    /// <summary>Lấy Booking theo Id kèm Items và Event để hiển thị trang Success</summary>
    Task<Booking?> GetBookingWithDetailsAsync(Guid bookingId);

    /// <summary>Lấy danh sách BookingItem theo EventId</summary>
    Task<IEnumerable<BookingItem>> GetBookingItemsByEventIdAsync(Guid eventId);

    /// <summary>Lấy danh sách đơn đặt vé của 1 User kèm thông tin Event, Venue và TicketType</summary>
    Task<IEnumerable<Booking>> GetBookingsByUserIdAsync(Guid userId);

    /// <summary>Lấy Booking có tracking kèm BookingItems để cập nhật trạng thái (Thanh toán / Hủy)</summary>
    Task<Booking?> GetBookingForUpdateAsync(Guid bookingId);

    /// <summary>
    /// Hoàn trả lại AvailableSeats khi hủy vé bằng SQL UPDATE nguyên tử.
    /// </summary>
    Task<int> ReleaseSeatsAsync(Guid ticketTypeId, int quantity);

    /// <summary>Lấy danh sách các đơn PendingPayment đã quá hạn PaymentDeadline để chạy Job hủy tự động</summary>
    Task<List<Booking>> GetExpiredPendingBookingsAsync();
}
