using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MiniEventTicketing.Common.Pagination;
using MiniEventTicketing.ViewModels.Event;
using Microsoft.AspNetCore.Authorization;
using MiniEventTicketing.Enums;
using MiniEventTicketing.Interfaces;
using MiniEventTicketing.Options;

namespace MiniEventTicketing.Controllers;

public class EventsController(
    IEventService eventService,
    IVenueService venueService,
    IBookingService bookingService) : Controller
{
    // GET: /Events
    public async Task<IActionResult> Index([FromQuery] PaginationParameters pagination)
    {
        var result = await eventService.GetPagedAsync(pagination);
        return View(result);
    }

    // GET: /Events/Search
    public async Task<IActionResult> Search([FromQuery] EventSearch request)
    {
        var events = await eventService.SearchAsync(request);
        ViewBag.SearchRequest = request;
        await PopulateVenueDropdownAsync(request.VenueId);
        return View(events);
    }

    // GET: /Events/Detail/5
    public async Task<IActionResult> Detail(Guid? id)
    {
        if (id == null) return NotFound();

        var eventVm = await eventService.GetByIdAsync(id.Value);
        if (eventVm == null) return NotFound();

        return View(eventVm);
    }

    // GET: /Events/Create
    [Authorize(Roles = $"{RoleNames.Administrator},{RoleNames.Organizer}")]
    public async Task<IActionResult> Create()
    {
        await PopulateVenueDropdownAsync();
        return View();
    }

    // POST: /Events/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = $"{RoleNames.Administrator},{RoleNames.Organizer}")]
    public async Task<IActionResult> Create(EventCreateViewModel model)
    {
        if (ModelState.IsValid)
        {
            // Kiểm tra tổng số ghế của các loại vé không vượt quá sức chứa của địa điểm
            var venue = await venueService.GetByIdAsync(model.VenueId);
            if (venue != null)
            {
                var totalTicketSeats = model.TicketTypes?.Sum(t => t.TotalSeats) ?? 0;
                if (totalTicketSeats > venue.TotalSeats)
                {
                    ModelState.AddModelError(string.Empty, $"Tổng số lượng vé phát hành ({totalTicketSeats}) vượt quá sức chứa của địa điểm ({venue.TotalSeats}).");
                }
                else if (model.TicketTypes == null || model.TicketTypes.Count == 0)
                {
                    ModelState.AddModelError(string.Empty, "Vui lòng thêm ít nhất một loại vé cho sự kiện.");
                }
            }

            if (ModelState.IsValid)
            {
                await eventService.CreateAsync(model);
                TempData["Success"] = "Tạo sự kiện thành công!";
                return RedirectToAction(nameof(Index));
            }
        }

        await PopulateVenueDropdownAsync(model.VenueId);
        return View(model);
    }

    // GET: /Events/Edit/5
    [Authorize(Roles = $"{RoleNames.Administrator},{RoleNames.Organizer}")]
    public async Task<IActionResult> Edit(Guid? id)
    {
        if (id == null) return NotFound();

        var eventVm = await eventService.GetByIdAsync(id.Value);
        if (eventVm == null) return NotFound();

        var model = new EventUpdateViewModel
        {
            Id = eventVm.Id,
            Title = eventVm.Title,
            Description = eventVm.Description,
            BannerUrl = eventVm.BannerUrl,
            VenueId = eventVm.VenueId,
            StartDate = eventVm.StartDate,
            EndDate = eventVm.EndDate,
            Status = eventVm.Status,
            RowVersion = eventVm.RowVersion
        };

        await PopulateVenueDropdownAsync(model.VenueId);
        return View(model);
    }

    // POST: /Events/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = $"{RoleNames.Administrator},{RoleNames.Organizer}")]
    public async Task<IActionResult> Edit(Guid id, EventUpdateViewModel model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                var result = await eventService.UpdateAsync(model);
                if (!result) return NotFound();

                TempData["Success"] = "Cập nhật sự kiện thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await PopulateVenueDropdownAsync(model.VenueId);
        return View(model);
    }

    // GET: /Events/Delete/5
    [Authorize(Roles = $"{RoleNames.Administrator},{RoleNames.Organizer}")]
    public async Task<IActionResult> Delete(Guid? id)
    {
        if (id == null) return NotFound();

        var eventVm = await eventService.GetByIdAsync(id.Value);
        if (eventVm == null) return NotFound();

        return View(eventVm);
    }

    // POST: /Events/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = $"{RoleNames.Administrator},{RoleNames.Organizer}")]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var result = await eventService.DeleteAsync(id);
        if (!result) return NotFound();

        TempData["Success"] = "Xóa sự kiện thành công!";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Events/Stock/5
    [Authorize(Roles = $"{RoleNames.Administrator},{RoleNames.Organizer}")]
    public async Task<IActionResult> AdjustStock(Guid? id)
    {
        if (id == null) return NotFound();

        var model = await eventService.GetAdjustStockViewModelAsync(id.Value);
        if (model == null) return NotFound();

        return View("AdjustStock", model);
    }

    // POST: /Events/Stock/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = $"{RoleNames.Administrator},{RoleNames.Organizer}")]
    public async Task<IActionResult> AdjustStock(Guid id, AdjustStockViewModel model)
    {
        if (id != model.TicketTypeId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                var result = await eventService.AdjustStockAsync(model);
                if (!result) return NotFound();

                TempData["Success"] = "Điều chỉnh số lượng ghế thành công!";
                return RedirectToAction(nameof(Detail), new { id = model.EventId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        return View("AdjustStock", model);
    }

    // ─── Private Helpers ───────────────────────────────────────────────────────

    // GET: /Events/BookingHistory/5
    [Authorize(Roles = $"{RoleNames.Administrator},{RoleNames.Organizer}")]
    public async Task<IActionResult> BookingHistory(Guid? id)
    {
        if (id == null) return NotFound();

        var eventVm = await eventService.GetByIdAsync(id.Value);
        if (eventVm == null) return NotFound();

        var history = await bookingService.GetBookingHistoryByEventAsync(id.Value);

        ViewBag.EventTitle = eventVm.Title;
        ViewBag.EventId    = id.Value;

        return View(history);
    }

    private async Task PopulateVenueDropdownAsync(Guid? selectedVenueId = null)
    {
        var venues = await venueService.GetAllAsync();
        ViewBag.Venues = new SelectList(venues, "Id", "Name", selectedVenueId);
    }
}
