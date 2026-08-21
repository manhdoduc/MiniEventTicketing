using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.ViewModels.Booking;
using Microsoft.AspNetCore.Authorization;
using MiniEventTicketing.Common.Constants;

namespace MiniEventTicketing.Controllers;

[Authorize]
public class BookingsController(
    IBookingService bookingService,
    IEventService eventService) : Controller
{
    // GET: /Bookings/Create?eventId=xxx&ticketTypeId=yyy
    public async Task<IActionResult> Create([FromQuery] Guid? eventId = null, [FromQuery] Guid? ticketTypeId = null)
    {
        await PopulateDropdownsAsync(eventId);
        var model = new BookingCreateViewModel();
        if (eventId.HasValue)
        {
            model.EventId = eventId.Value;
        }
        if (ticketTypeId.HasValue)
        {
            model.TicketTypeId = ticketTypeId.Value;
        }
        return View(model);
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

        await PopulateDropdownsAsync(model.EventId);
        return View(model);
    }

    // GET: /Bookings
    // GET: /Bookings/Index
    public async Task<IActionResult> Index()
    {
        var bookings = await bookingService.GetMyBookingsAsync();
        return View(bookings);
    }

    // GET: /Bookings/Details/5
    public async Task<IActionResult> Details(Guid id)
    {
        try
        {
            var booking = await bookingService.GetByIdAsync(id);
            if (booking == null) return NotFound();
            return View(booking);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    // POST: /Bookings/Pay/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pay(Guid id)
    {
        try
        {
            var result = await bookingService.PayAsync(id);
            if (result)
            {
                TempData["Success"] = "Thanh toán thành công! Vé của bạn đã được xác nhận.";
            }
            else
            {
                TempData["Error"] = "Không tìm thấy thông tin đơn đặt vé.";
            }
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    // POST: /Bookings/Cancel/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(Guid id)
    {
        try
        {
            var result = await bookingService.CancelAsync(id);
            if (result)
            {
                TempData["Success"] = "Đã hủy đơn đặt vé thành công và hoàn trả số lượng ghế.";
            }
            else
            {
                TempData["Error"] = "Không tìm thấy thông tin đơn đặt vé.";
            }
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    // GET: /Bookings/Success/5
    public async Task<IActionResult> Success(Guid id)
    {
        try
        {
            var booking = await bookingService.GetByIdAsync(id);
            if (booking == null) return NotFound();
            return View(booking);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    // GET: /Bookings/GetTicketTypes?eventId=xxx
    // API endpoint cho JavaScript trong trang Create để load danh sách loại vé
    [HttpGet]
    public async Task<IActionResult> GetTicketTypes(Guid eventId)
    {
        var eventVm = await eventService.GetByIdAsync(eventId);
        if (eventVm == null)
            return Json(Array.Empty<object>());

        var ticketTypes = eventVm.TicketTypes.Select(t => new
        {
            id = t.Id,
            name = t.Name,
            price = t.Price,
            availableSeats = t.AvailableSeats
        });

        return Json(ticketTypes);
    }    

    // ─── Private Helpers ───────────────────────────────────────────────────────

    private async Task PopulateDropdownsAsync(Guid? selectedEventId = null)
    {
        var allEvents = await eventService.GetAllAsync();
        var activeEvents = allEvents
            .Where(e => (e.Status == Enums.EventStatus.Published && e.EndDate > DateTime.UtcNow)
                     || (selectedEventId.HasValue && e.Id == selectedEventId.Value))
            .ToList();

        ViewBag.Events = new SelectList(activeEvents, "Id", "Title", selectedEventId);
    }
}
