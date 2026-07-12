using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MiniEventTicketing.Common.Constants;
using MiniEventTicketing.Common.fillter;
using MiniEventTicketing.Common.Filters;
using MiniEventTicketing.Common.Pagination;
using MiniEventTicketing.Data;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.Models;
using MiniEventTicketing.ViewModels.Event;
using MiniEventTicketing.ViewModels.Shared;
using System.Security.Claims;

namespace MiniEventTicketing.Controllers;

public class EventsController(
    IEventService eventService,
    ITicketTypeService ticketTypeService,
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
    [Authorize(Policy = PolicyNames.CanCreateEvents)]
    public async Task<IActionResult> Create()
    {
        await PopulateVenueDropdownAsync();
        return View();
    }

    // POST: /Events/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = PolicyNames.CanCreateEvents)]
    public async Task<IActionResult> Create(EventCreateViewModel model)
    {
        if (ModelState.IsValid)
        {
            await eventService.CreateAsync(model);
            TempData["Success"] = "Tạo sự kiện thành công!";
            return RedirectToAction(nameof(Index));
        }

        await PopulateVenueDropdownAsync(model.VenueId);
        return View(model);
    }

    // GET: /Events/Edit/5
    [Authorize(Policy = PolicyNames.CanManageEvents)]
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
    [Authorize(Policy = PolicyNames.CanManageEvents)]
    [LogSensitiveAction("EditEvent")]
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
    [Authorize(Policy = PolicyNames.CanDeleteEvents)]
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
    [Authorize(Policy = PolicyNames.CanDeleteEvents)]
    [LogSensitiveAction("DeleteEvent")]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var result = await eventService.DeleteAsync(id);
        if (!result) return NotFound();

        TempData["Success"] = "Xóa sự kiện thành công!";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Events/Stock/5
    [Authorize(Policy = PolicyNames.CanAdjustStock)]
    public async Task<IActionResult> AdjustStock(Guid? id)
    {
        if (id == null) return NotFound();

        var model = await ticketTypeService.GetAdjustStockViewModelAsync(id.Value);
        if (model == null) return NotFound();

        return View("AdjustStock", model);
    }

    // POST: /Events/Stock/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = PolicyNames.CanAdjustStock)]
    public async Task<IActionResult> AdjustStock(Guid id, AdjustStockViewModel model)
    {
        if (id != model.TicketTypeId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                var result = await ticketTypeService.AdjustStockAsync(model);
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

    // ─── Banner Image Actions ───────────────────────────────────────────────────

    // POST: /Events/{id}/UploadBanner  (tương đương PUT /avatar ở API)
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = PolicyNames.CanManageBanner)]
    public async Task<IActionResult> UploadBanner(Guid id, [FromForm] UploadImageDto dto)
    {
        try
        {
            var url = await eventService.UploadBannerAsync(dto.File, id);
            return Json(new { success = true, url });
        }
        catch (Exception ex)
        {
            var dbContext = HttpContext.RequestServices.GetRequiredService<ApplicationDbContext>();
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            _ = Guid.TryParse(userIdStr, out var userId);
            
            dbContext.SecurityLogs.Add(new SecurityLog
            {
                Action = "UploadRejected",
                Result = "Failed",
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown",
                Details = ex.Message,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId != Guid.Empty ? userId : null
            });
            await dbContext.SaveChangesAsync();

            return Json(new { success = false, message = ex.Message });
        }
    }

    // POST: /Events/{id}/DeleteBanner  (tương đương DELETE /avatar ở API)
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = PolicyNames.CanManageBanner)]
    [LogSensitiveAction("DeleteBanner")]
    public async Task<IActionResult> DeleteBanner(Guid id)
    {
        try
        {
            await eventService.DeleteImageAsync(id);
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    // ─── Private Helpers ───────────────────────────────────────────────────────

    // GET: /Events/BookingHistory/5
    [Authorize(Policy = PolicyNames.CanViewBookingHistory)]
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
