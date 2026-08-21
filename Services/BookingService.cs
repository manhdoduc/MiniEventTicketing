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
    IEventRepository eventRepository,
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

            // ── Bước 1.1: Kiểm tra Event có đang mở bán và còn hạn không ────────
            var eventEntity = await eventRepository.GetByIdAsync(model.EventId);
            if (eventEntity == null)
                throw new InvalidOperationException("Sự kiện không tồn tại.");

            if (eventEntity.Status != EventStatus.Published || eventEntity.EndDate <= DateTime.UtcNow)
                throw new InvalidOperationException("Sự kiện này hiện không mở bán hoặc đã kết thúc.");

            // ── Bước 2: Lấy thông tin TicketType (no-tracking, chỉ đọc giá + tên) ─
            var ticketType = await bookingRepository.GetTicketTypeInfoAsync(model.TicketTypeId);

            if (ticketType == null)
                throw new InvalidOperationException("Loại vé không tồn tại.");

            if (ticketType.EventId != model.EventId)
                throw new InvalidOperationException("Loại vé không thuộc sự kiện này.");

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
                PaymentDeadline = DateTime.UtcNow.AddHours(1), // Hạn thanh toán 1 giờ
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

        var isConfirmed = booking.Status == BookingStatus.Confirmed;

        return new BookingViewModel
        {
            Id              = booking.Id,
            BookingCode     = isConfirmed ? booking.BookingCode : "[Chờ thanh toán]",
            EventTitle      = booking.Event?.Title ?? string.Empty,
            EventBannerUrl  = booking.Event?.BannerUrl,
            VenueName       = booking.Event?.Venue?.Name ?? string.Empty,
            VenueAddress    = booking.Event?.Venue?.Address ?? string.Empty,
            EventStartDate  = booking.Event?.StartDate ?? DateTime.MinValue,
            TotalAmount     = booking.TotalAmount,
            Status          = booking.Status,
            PaymentDeadline = booking.PaymentDeadline,
            PaidAt          = booking.PaidAt,
            CreatedAt       = booking.CreatedAt,
            ShippingAddress = booking.ShippingAddress,
            QrCodeDataUrl   = isConfirmed ? GenerateQrCodeDataUrl(booking.BookingCode) : null,
            Items           = booking.BookingItems.Select(bi => new BookingItemViewModel
            {
                TicketTypeName = bi.TicketType?.Name ?? string.Empty,
                UnitPrice      = bi.UnitPrice,
                Quantity       = bi.Quantity
            }).ToList()
        };
    }

    public async Task<List<MyBookingListViewModel>> GetMyBookingsAsync()
    {
        var userId = currentUser.UserId;
        if (userId == Guid.Empty)
            throw new InvalidOperationException("Bạn cần đăng nhập để xem lịch sử vé.");

        var bookings = await bookingRepository.GetBookingsByUserIdAsync(userId);

        return bookings.Select(b => new MyBookingListViewModel
        {
            Id             = b.Id,
            BookingCode    = b.Status == BookingStatus.Confirmed ? b.BookingCode : "[Chờ thanh toán]",
            EventTitle     = b.Event?.Title ?? "N/A",
            EventBannerUrl = b.Event?.BannerUrl,
            VenueName      = b.Event?.Venue?.Name ?? "N/A",
            EventStartDate = b.Event?.StartDate ?? DateTime.MinValue,
            TotalAmount    = b.TotalAmount,
            Status         = b.Status,
            PaymentDeadline = b.PaymentDeadline,
            CreatedAt      = b.CreatedAt,
            TicketSummary  = b.BookingItems.Select(bi => $"{bi.Quantity}x {bi.TicketType?.Name ?? "Vé"}").ToList()
        }).ToList();
    }

    public async Task<bool> PayAsync(Guid bookingId)
    {
        var booking = await bookingRepository.GetBookingForUpdateAsync(bookingId);
        if (booking == null) return false;

        if (booking.UserId != currentUser.UserId)
            throw new UnauthorizedAccessException("Bạn không có quyền thanh toán đơn đặt vé này.");

        if (booking.Status != BookingStatus.PendingPayment)
            throw new InvalidOperationException("Đơn đặt vé này không ở trạng thái chờ thanh toán.");

        if (DateTime.UtcNow > booking.PaymentDeadline)
            throw new InvalidOperationException("Đơn đặt vé đã quá hạn thanh toán.");

        booking.Status = BookingStatus.Confirmed;
        booking.PaidAt = DateTime.UtcNow;

        await unitOfWork.SaveChangesAsync();
        logger.LogInformation("Booking {BookingId} successfully paid (Mock)", booking.Id);
        return true;
    }

    public async Task<bool> CancelAsync(Guid bookingId)
    {
        var booking = await bookingRepository.GetBookingForUpdateAsync(bookingId);
        if (booking == null) return false;

        if (booking.UserId != currentUser.UserId)
            throw new UnauthorizedAccessException("Bạn không có quyền hủy đơn đặt vé này.");

        if (booking.Status != BookingStatus.PendingPayment)
            throw new InvalidOperationException("Chỉ có thể hủy đơn đặt vé đang chờ thanh toán.");

        await using var transaction = await unitOfWork.BeginTransactionAsync();
        try
        {
            // 1. Cập nhật trạng thái thành Cancelled
            booking.Status = BookingStatus.Cancelled;

            // 2. Hoàn lại số ghế cho từng loại vé
            foreach (var item in booking.BookingItems)
            {
                await bookingRepository.ReleaseSeatsAsync(item.TicketTypeId, item.Quantity);
            }

            await unitOfWork.SaveChangesAsync();
            await transaction.CommitAsync();

            logger.LogInformation("Booking {BookingId} cancelled and seats released", booking.Id);
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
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

    /// <summary>Sinh ảnh QR Code dạng Data URL Base64 bằng thư viện QRCoder</summary>
    private static string GenerateQrCodeDataUrl(string text)
    {
        using var qrGenerator = new QRCoder.QRCodeGenerator();
        using var qrCodeData  = qrGenerator.CreateQrCode(text, QRCoder.QRCodeGenerator.ECCLevel.Q);
        var qrCode            = new QRCoder.PngByteQRCode(qrCodeData);
        byte[] qrBytes        = qrCode.GetGraphic(20);
        return $"data:image/png;base64,{Convert.ToBase64String(qrBytes)}";
    }
}
