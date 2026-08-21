using Microsoft.Extensions.Logging;
using MiniEventTicketing.Enums;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;

namespace MiniEventTicketing.Services;

public class TicketingBackgroundService(
    IBookingRepository bookingRepository,
    IEventRepository eventRepository,
    IUnitOfWork unitOfWork,
    ILogger<TicketingBackgroundService> logger) : ITicketingBackgroundService
{
    public async Task ProcessExpiredBookingsAsync()
    {
        var expiredBookings = await bookingRepository.GetExpiredPendingBookingsAsync();

        if (expiredBookings.Count == 0)
        {
            return;
        }

        logger.LogInformation("[Hangfire] Bắt đầu xử lý {Count} đơn đặt vé quá hạn thanh toán...", expiredBookings.Count);

        foreach (var booking in expiredBookings)
        {
            await using var transaction = await unitOfWork.BeginTransactionAsync();
            try
            {
                // 1. Cập nhật trạng thái đơn thành Cancelled
                booking.Status = BookingStatus.Cancelled;

                // 2. Hoàn lại số ghế vào kho vé
                foreach (var item in booking.BookingItems)
                {
                    await bookingRepository.ReleaseSeatsAsync(item.TicketTypeId, item.Quantity);
                }

                await unitOfWork.SaveChangesAsync();
                await transaction.CommitAsync();

                logger.LogInformation(
                    "[Hangfire] Đã tự động hủy đơn vé {BookingCode} (ID: {BookingId}) và hoàn trả lại số ghế.",
                    booking.BookingCode,
                    booking.Id);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                logger.LogError(ex, "[Hangfire] Lỗi khi tự động hủy đơn vé {BookingId}", booking.Id);
            }
        }
    }

    public async Task ProcessExpiredAndCancelledEventsAsync()
    {
        logger.LogInformation("[Hangfire] Bắt đầu quét kiểm tra trạng thái các sự kiện...");

        // 1. Chuyển các sự kiện Published đã qua EndDate sang Completed
        var eventsToComplete = await eventRepository.GetEventsToCompleteAsync();
        foreach (var evt in eventsToComplete)
        {
            evt.Status = EventStatus.Completed;
            logger.LogInformation(
                "[Hangfire] Sự kiện '{Title}' (ID: {EventId}) đã kết thúc -> Cập nhật trạng thái Completed.",
                evt.Title,
                evt.Id);
        }

        // 2. Xóa mềm các sự kiện Completed hoặc Cancelled sau 1 ngày vào Thùng rác
        var eventsToCleanup = await eventRepository.GetEventsToCleanupAsync();
        foreach (var evt in eventsToCleanup)
        {
            eventRepository.Delete(evt); // Kích hoạt soft delete interceptor trong AppDbContext
            logger.LogInformation(
                "[Hangfire] Sự kiện '{Title}' (ID: {EventId}) đã hết hạn/hủy quá 1 ngày -> Tự động xóa mềm vào Thùng rác.",
                evt.Title,
                evt.Id);
        }

        if (eventsToComplete.Count > 0 || eventsToCleanup.Count > 0)
        {
            await unitOfWork.SaveChangesAsync();
        }
    }
}
