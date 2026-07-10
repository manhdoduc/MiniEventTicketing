using Microsoft.Extensions.Logging;
using MiniEventTicketing.Data;
using MiniEventTicketing.Enums;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.Models;
using MiniEventTicketing.ViewModels.Booking;

namespace MiniEventTicketing.Services;

public class BookingService(
    IBookingRepository bookingRepository,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    ILogger<BookingService> logger) : IBookingService
{
    public async Task<Guid> CreateAsync(BookingCreateViewModel model)
    {
        var userId = currentUser.UserId;
        // Bắt đầu transaction
        await using var transaction = await unitOfWork.BeginTransactionAsync();

        try
        {
            // ── Bước 1: Kiểm tra user đã đăng nhập chưa ─────────────────────────
            if (userId == Guid.Empty)
                throw new InvalidOperationException("Bạn cần đăng nhập để đặt vé.");

            // ── Bước 2: Lấy thông tin TicketType (no-tracking, chỉ đọc giá + tên) ─
            var ticketType = await bookingRepository.GetTicketTypeInfoAsync(model.TicketTypeId);

            if (ticketType == null)
                throw new InvalidOperationException("Loại vé không tồn tại.");

            // ── Bước 3: Atomic reservation — trừ AvailableSeats trực tiếp bằng SQL ─
            //    UPDATE ... SET AvailableSeats -= @qty WHERE AvailableSeats >= @qty
            //    SQL Server lock row tự động trong UPDATE → không race condition.
            //    Nếu 2 users đặt đồng thời ghế cuối cùng:
            //      - User A: UPDATE thành công (rows = 1), AvailableSeats giảm
            //      - User B: WHERE fail vì AvailableSeats đã bị trừ → rows = 0
            var rowsAffected = await bookingRepository.ReserveSeatsAsync(model.TicketTypeId, model.Quantity);
            if (rowsAffected == 0)
            {
                throw new InvalidOperationException(
                    $"Không đủ ghế cho loại vé '{ticketType.Name}'. Vui lòng giảm số lượng hoặc chọn loại vé khác.");
            }

            // ── Bước 4: Tạo Booking (ghế đã được reserve ở bước 3) ──────────────
            var booking = new Booking
            {
                UserId          = userId,
                EventId         = model.EventId,
                BookingCode     = GenerateBookingCode(),
                TotalAmount     = ticketType.Price * model.Quantity,
                Status          = BookingStatus.PendingPayment,
                PaymentDeadline = DateTime.UtcNow.AddHours(24),
                ShippingAddress = model.ShippingAddress,

                BookingItems =
                [
                    new BookingItem
                    {
                        TicketTypeId = ticketType.Id,
                        Quantity     = model.Quantity,
                        UnitPrice    = ticketType.Price   
                    }
                ]
            };

            // ── Bước 5: Lưu Booking + BookingItem ────────────────────────────────
            bookingRepository.AddBooking(booking);
            await unitOfWork.SaveChangesAsync();

            // ── Bước 6: Commit transaction ────────────────────────────────────────
            await transaction.CommitAsync();
            
            logger.LogInformation("Created new booking {BookingId} with code '{BookingCode}'", booking.Id, booking.BookingCode);

            return booking.Id;
        }
        catch
        {
            // Rollback nếu bất kỳ bước nào thất bại
            // (bao gồm cả trường hợp ReserveSeatsAsync thành công nhưng AddBookingAsync thất bại
            //  → AvailableSeats sẽ được rollback về giá trị cũ nhờ transaction)
            await transaction.RollbackAsync();
            throw; 
        }
    }

    public async Task<BookingViewModel?> GetByIdAsync(Guid bookingId)
    {
        var booking = await bookingRepository.GetBookingWithDetailsAsync(bookingId);
        if (booking == null) return null;

        if (booking.UserId != currentUser.UserId)
            throw new UnauthorizedAccessException("Bạn không có quyền truy cập booking này.");

        return new BookingViewModel
        {
            Id              = booking.Id,
            BookingCode     = booking.BookingCode,
            EventTitle      = booking.Event?.Title ?? string.Empty,
            TotalAmount     = booking.TotalAmount,
            Status          = booking.Status,
            PaymentDeadline = booking.PaymentDeadline,
            Items           = booking.BookingItems.Select(bi => new BookingItemViewModel
            {
                TicketTypeName = bi.TicketType?.Name ?? string.Empty,
                UnitPrice      = bi.UnitPrice,
                Quantity       = bi.Quantity
            }).ToList()
        };
    }


    public async Task<List<EventBookingHistoryViewModel>> GetBookingHistoryByEventAsync(Guid eventId)
    {
        var items = await bookingRepository.GetBookingItemsByEventIdAsync(eventId);
        return items.Select(bi => new EventBookingHistoryViewModel
        {
            BookingCode    = bi.Booking?.BookingCode ?? string.Empty,
            CustomerName   = bi.Booking?.User?.UserName ?? string.Empty,
            TicketTypeName = bi.TicketType?.Name ?? string.Empty,
            Quantity       = bi.Quantity,
            TotalAmount    = bi.SubTotal,
            Status         = bi.Booking?.Status ?? BookingStatus.PendingPayment,
        }).ToList();
    }

    // ── Private Helpers ────────────────────────────────────────────────────────

    /// <summary>Sinh BookingCode dạng BK-YYYYMMDD-XXXX</summary>
    private static string GenerateBookingCode()
    {
        var datePart   = DateTime.UtcNow.ToString("yyyyMMdd");
        var randomPart = Guid.NewGuid().ToString("N")[..8].ToUpper();
        return $"BK-{datePart}-{randomPart}";
    }
}
