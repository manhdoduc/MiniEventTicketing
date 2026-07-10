using MiniEventTicketing.ViewModels.Booking;

namespace MiniEventTicketing.Interfaces.Services;

public interface IBookingService
{
    /// <summary>
    /// Tạo đơn đặt vé với transaction:
    /// - Kiểm tra AvailableSeats >= Quantity
    /// - Tạo Booking + BookingItem
    /// - Trừ AvailableSeats
    /// - Commit hoặc Rollback nếu lỗi
    /// Trả về BookingId nếu thành công, ném exception nếu thất bại.
    /// </summary>
    Task<Guid> CreateAsync(BookingCreateViewModel model);

    /// <summary>Lấy chi tiết booking để hiển thị trang Success</summary>
    Task<BookingViewModel?> GetByIdAsync(Guid bookingId);

    /// <summary>Lấy toàn bộ lịch sử booking của một Event (dành cho Admin/Organizer)</summary>
    Task<List<EventBookingHistoryViewModel>> GetBookingHistoryByEventAsync(Guid eventId);
}
