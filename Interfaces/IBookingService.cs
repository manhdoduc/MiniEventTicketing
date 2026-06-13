using MiniEventTicketing.ViewModels.Booking;

namespace MiniEventTicketing.Interfaces;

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
    Task<int> CreateAsync(BookingCreateViewModel model, string userId);

    /// <summary>Lấy chi tiết booking để hiển thị trang Success</summary>
    Task<BookingViewModel?> GetByIdAsync(int bookingId);
}
