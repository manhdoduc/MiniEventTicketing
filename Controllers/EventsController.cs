using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MiniEventTicketing.Interfaces;
using MiniEventTicketing.ViewModels.Event;

namespace MiniEventTicketing.Controllers;

public class EventsController(IEventService eventService, IVenueService venueService) : Controller
{
    // GET: /Events
    public async Task<IActionResult> Index()
    {
        var events = await eventService.GetAllAsync();
        return View(events);
    }

    // GET: /Events/Detail/5
    public async Task<IActionResult> Detail(int? id)
    {
        if (id == null) return NotFound();

        var eventVm = await eventService.GetByIdAsync(id.Value);
        if (eventVm == null) return NotFound();

        return View(eventVm);
    }

    // GET: /Events/Create
    public async Task<IActionResult> Create()
    {
        await PopulateVenueDropdownAsync();
        return View();
    }

    // POST: /Events/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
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
    public async Task<IActionResult> Edit(int? id)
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
            Status = eventVm.Status
        };

        await PopulateVenueDropdownAsync(model.VenueId);
        return View(model);
    }

    // POST: /Events/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EventUpdateViewModel model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var result = await eventService.UpdateAsync(model);
            if (!result) return NotFound();

            TempData["Success"] = "Cập nhật sự kiện thành công!";
            return RedirectToAction(nameof(Index));
        }

        await PopulateVenueDropdownAsync(model.VenueId);
        return View(model);
    }

    // GET: /Events/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var eventVm = await eventService.GetByIdAsync(id.Value);
        if (eventVm == null) return NotFound();

        return View(eventVm);
    }

    // POST: /Events/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await eventService.DeleteAsync(id);
        if (!result) return NotFound();

        TempData["Success"] = "Xóa sự kiện thành công!";
        return RedirectToAction(nameof(Index));
    }

    // ─── Private Helpers ───────────────────────────────────────────────────────

    private async Task PopulateVenueDropdownAsync(int? selectedVenueId = null)
    {
        var venues = await venueService.GetAllAsync();
        ViewBag.Venues = new SelectList(venues, "Id", "Name", selectedVenueId);
    }
}
