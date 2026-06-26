using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MiniEventTicketing.Interfaces;
using MiniEventTicketing.ViewModels.Booking;
using Microsoft.AspNetCore.Authorization;

namespace MiniEventTicketing.Controllers;

[Authorize]
public class BookingsController(
    IBookingService bookingService,
    IEventService eventService) : Controller
{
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
            var bookingId = await bookingService.CreateAsync(model);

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
    public async Task<IActionResult> Success(Guid id)
    {
        var booking = await bookingService.GetByIdAsync(id);
        if (booking == null) return NotFound();

        return View(booking);
    }

    // GET: /Bookings/GetTicketTypes?eventId={eventId}
    [HttpGet]
    public async Task<IActionResult> GetTicketTypes(Guid eventId)
    {
        var eventVm = await eventService.GetByIdAsync(eventId);
        if (eventVm == null) return NotFound();

        var ticketTypes = eventVm.TicketTypes.Select(t => new {
            id = t.Id,
            name = t.Name,
            price = t.Price,
            availableSeats = t.AvailableSeats,
            totalSeats = t.TotalSeats
        });

        return Json(ticketTypes);
    }

    // ─── Private Helpers ───────────────────────────────────────────────────────

    private async Task PopulateDropdownsAsync(Guid? selectedEventId = null)
    {
        var events = await eventService.GetAllAsync();
        ViewBag.Events = new SelectList(events, "Id", "Title", selectedEventId);
    }
}
