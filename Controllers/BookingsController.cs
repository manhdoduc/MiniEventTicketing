using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MiniEventTicketing.Interfaces;
using MiniEventTicketing.ViewModels.Booking;

namespace MiniEventTicketing.Controllers;

public class BookingsController(
    IBookingService bookingService,
    IEventService eventService) : Controller
{
    // Hardcode userId tạm — TODO: thay bằng User.FindFirstValue(ClaimTypes.NameIdentifier) khi có auth
    private const string DemoUserId = "demo-user-id";

    // GET: /Bookings/Create
    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();
        return View(new BookingCreateViewModel());
    }

    // POST: /Bookings/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(model.EventId);
            return View(model);
        }

        try
        {
            var bookingId = await bookingService.CreateAsync(model, DemoUserId);

            TempData["Success"] = "Đặt vé thành công!";
            return RedirectToAction(nameof(Success), new { id = bookingId });
        }
        catch (InvalidOperationException ex)
        {
            // Lỗi nghiệp vụ: không đủ ghế, loại vé không tồn tại...
            ModelState.AddModelError(string.Empty, ex.Message);
        }
        catch (Exception)
        {
            // Lỗi hệ thống: DB error, network...
            ModelState.AddModelError(string.Empty, "Đã xảy ra lỗi khi đặt vé. Vui lòng thử lại.");
        }

        await PopulateDropdownsAsync(model.EventId);
        return View(model);
    }

    // GET: /Bookings/Success/5
    public async Task<IActionResult> Success(int id)
    {
        var booking = await bookingService.GetByIdAsync(id);
        if (booking == null) return NotFound();

        return View(booking);
    }

    // ─── Private Helpers ───────────────────────────────────────────────────────

    private async Task PopulateDropdownsAsync(int? selectedEventId = null)
    {
        var events = await eventService.GetAllAsync();
        ViewBag.Events = new SelectList(events, "Id", "Title", selectedEventId);
    }
}
