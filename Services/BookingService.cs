using MiniEventTicketing.Data;
using MiniEventTicketing.Enums;
using MiniEventTicketing.Interfaces;
using MiniEventTicketing.Models;
using MiniEventTicketing.ViewModels.Booking;

namespace MiniEventTicketing.Services;

public class BookingService(
    IBookingRepository bookingRepository,
    ApplicationDbContext context,
    ICurrentUserService currentUser) : IBookingService
{
    public async Task<Guid> CreateAsync(BookingCreateViewModel model)
    {
        var userId = currentUser.UserId; // fallback nếu currentUser không có UserId (ví dụ khi test)
        // Bắt đầu transaction
        await using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            // ── Bước 1: Lấy TicketType (tracked) để kiểm tra tồn kho ──────────
            var ticketType = await bookingRepository.GetTicketTypeTrackedAsync(model.TicketTypeId);

            if (ticketType == null)
                throw new InvalidOperationException("Loại vé không tồn tại.");

            // ── Bước 2: Kiểm tra số ghế còn lại ──────────────────────────────
            if (ticketType.AvailableSeats < model.Quantity)
                throw new InvalidOperationException(
                    $"Không đủ ghế. Chỉ còn {ticketType.AvailableSeats} ghế cho loại vé '{ticketType.Name}'.");

            // ── Bước 3: Tạo Booking ───────────────────────────────────────────
            var booking = new Booking
            {
                UserId          = userId,
                EventId         = model.EventId,
                BookingCode     = GenerateBookingCode(),
                TotalAmount     = ticketType.Price * model.Quantity,
                Status          = BookingStatus.PendingPayment,
                PaymentDeadline = DateTime.UtcNow.AddHours(24),
                ShippingAddress = model.ShippingAddress,

                // ── Bước 4: Tạo BookingItem (snapshot giá lúc đặt) ────────────
                BookingItems =
                [
                    new BookingItem
                    {
                        TicketTypeId = ticketType.Id,
                        Quantity     = model.Quantity,
                        UnitPrice    = ticketType.Price   // snapshot giá, không FK nữa
                    }
                ]
            };

            // ── Bước 5: Trừ AvailableSeats ────────────────────────────────────
            ticketType.AvailableSeats -= model.Quantity;

            // ── Bước 6: Lưu tất cả (Booking + BookingItem + cập nhật TicketType)
            await bookingRepository.AddBookingAsync(booking);

            // ── Bước 7: Commit transaction ────────────────────────────────────
            await transaction.CommitAsync();

            return booking.Id;
        }
        catch
        {
            // Rollback nếu bất kỳ bước nào thất bại
            await transaction.RollbackAsync();
            throw; // ném lại để Controller bắt và hiển thị thông báo lỗi
        }
    }

    public async Task<BookingViewModel?> GetByIdAsync(Guid bookingId)
    {
        var booking = await bookingRepository.GetBookingWithDetailsAsync(bookingId);
        if (booking == null) return null;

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

    // ── Private Helpers ────────────────────────────────────────────────────────

    /// <summary>Sinh BookingCode dạng BK-YYYYMMDD-XXXX</summary>
    private static string GenerateBookingCode()
    {
        var datePart   = DateTime.UtcNow.ToString("yyyyMMdd");
        var randomPart = Guid.NewGuid().ToString("N")[..4].ToUpper();
        return $"BK-{datePart}-{randomPart}";
    }
}
