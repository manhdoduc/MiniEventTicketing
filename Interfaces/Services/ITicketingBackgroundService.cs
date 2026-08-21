namespace MiniEventTicketing.Interfaces.Services;

public interface ITicketingBackgroundService
{
    /// <summary>
    /// Quét và tự động hủy các đơn đặt vé PendingPayment đã quá hạn PaymentDeadline (1h)
    /// Đồng thời hoàn trả lại số ghế AvailableSeats cho sự kiện.
    /// </summary>
    Task ProcessExpiredBookingsAsync();

    /// <summary>
    /// Quét các sự kiện Published đã kết thúc (EndDate <= Now) để chuyển sang Completed.
    /// Tự động xóa mềm các sự kiện Completed/Cancelled sau 1 ngày vào Thùng rác.
    /// </summary>
    Task ProcessExpiredAndCancelledEventsAsync();
}
