using MiniEventTicketing.Data;
using MiniEventTicketing.Enums;
using MiniEventTicketing.Interfaces;
using MiniEventTicketing.Models;
using MiniEventTicketing.ViewModels.Booking;
using Serilog;

namespace MiniEventTicketing.Services;

public class BookingService(
    IBookingRepository bookingRepository,
    ApplicationDbContext context,
    ICurrentUserService currentUser) : IBookingService
{
    public async Task<Guid> CreateAsync(BookingCreateViewModel model)
    {
        var userId = currentUser.UserId;
        // Bắt đầu transaction
        await using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            // ── Bước 1: Kiểm tra user đã đăng nhập chưa ─────────────────────────
            if (userId == Guid.Empty)
                throw new InvalidOperationException("Bạn cần đăng nhập để đặt vé.");

            // ── Bước 2: Lấy TicketType (tracked) để kiểm tra tồn kho ──────────
            var ticketType = await bookingRepository.GetTicketTypeTrackedAsync(model.TicketTypeId);

            if (ticketType == null)
                throw new InvalidOperationException("Loại vé không tồn tại.");

            // ── Bước 3: Kiểm tra số ghế còn lại ──────────────────────────────
            if (ticketType.AvailableSeats < model.Quantity)
            {
                throw new InvalidOperationException(
                    $"Không đủ ghế. Chỉ còn {ticketType.AvailableSeats} ghế cho loại vé '{ticketType.Name}'.");
            }
            // ── Bước 4: Tạo Booking ───────────────────────────────────────────
            var booking = new Booking
            {
                UserId          = userId,
                EventId         = model.EventId,
                BookingCode     = GenerateBookingCode(),
                TotalAmount     = ticketType.Price * model.Quantity,
                Status          = BookingStatus.PendingPayment,
                PaymentDeadline = DateTime.UtcNow.AddHours(24),
                ShippingAddress = model.ShippingAddress,

                // ── Bước 5: Tạo BookingItem ───────────────────────────────────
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

            // ── Bước 6: Trừ AvailableSeats ────────────────────────────────────
            ticketType.AvailableSeats -= model.Quantity;

            // ── Bước 7: Lưu tất cả (Booking + BookingItem + cập nhật TicketType)
            await bookingRepository.AddBookingAsync(booking);

            // ── Bước 8: Commit transaction ────────────────────────────────────
            await transaction.CommitAsync();
            
            Log.Information("Created new booking {BookingId} with code '{BookingCode}'", booking.Id, booking.BookingCode);

            return booking.Id;
        }
        catch
        {
            // Rollback nếu bất kỳ bước nào thất bại
            await transaction.RollbackAsync();
            throw; 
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
        var randomPart = Guid.NewGuid().ToString("N")[..4].ToUpper();
        return $"BK-{datePart}-{randomPart}";
    }
}
