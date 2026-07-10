using Microsoft.AspNetCore.Mvc;
using MiniEventTicketing.Common.Pagination;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.ViewModels.Venue;
using Microsoft.AspNetCore.Authorization;
using MiniEventTicketing.Common.Constants;
using MiniEventTicketing.ViewModels.Shared;

namespace MiniEventTicketing.Controllers;

public class VenuesController(IVenueService venueService) : Controller
{
    // GET: Venues
    public async Task<IActionResult> Index([FromQuery] PaginationParameters pagination)
    {
        var result = await venueService.GetPagedAsync(pagination);
        return View(result);
    }

    // GET: Venues/Details/5
    public async Task<IActionResult> Details(Guid? id)
    {
        if (id == null) return NotFound();

        var venue = await venueService.GetByIdAsync(id.Value);
        if (venue == null) return NotFound();

        return View(venue);
    }

    // GET: Venues/Create
    [Authorize(Roles = $"{RoleNames.Administrator},{RoleNames.Organizer}")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Venues/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = $"{RoleNames.Administrator},{RoleNames.Organizer}")]
    public async Task<IActionResult> Create(VenueCreateViewModel model)
    {
        if (ModelState.IsValid)
        {
            await venueService.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    // GET: Venues/Edit/5
    [Authorize(Roles = $"{RoleNames.Administrator},{RoleNames.Organizer}")]
    public async Task<IActionResult> Edit(Guid? id)
    {
        if (id == null) return NotFound();

        var venue = await venueService.GetByIdAsync(id.Value);
        if (venue == null) return NotFound();

        var model = new VenueUpdateViewModel
        {
            Id = venue.Id,
            Name = venue.Name,
            Address = venue.Address,
            City = venue.City,
            Capacity = venue.Capacity,
            TotalSeats = venue.TotalSeats,
            Description = venue.Description,
            RowVersion = venue.RowVersion
        };

        return View(model);
    }

    // POST: Venues/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = $"{RoleNames.Administrator},{RoleNames.Organizer}")]
    public async Task<IActionResult> Edit(Guid id, VenueUpdateViewModel model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                var result = await venueService.UpdateAsync(model);
                if (!result) return NotFound();
                
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }
        return View(model);
    }

    // GET: Venues/Delete/5
    [Authorize(Roles = $"{RoleNames.Administrator},{RoleNames.Organizer}")]
    public async Task<IActionResult> Delete(Guid? id)
    {
        if (id == null) return NotFound();

        var venue = await venueService.GetByIdAsync(id.Value);
        if (venue == null) return NotFound();

        return View(venue);
    }

    // POST: Venues/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = $"{RoleNames.Administrator},{RoleNames.Organizer}")]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var result = await venueService.DeleteAsync(id);
        if (!result) return NotFound();
        
        return RedirectToAction(nameof(Index));
    }

    // ─── Venue Image Actions ───────────────────────────────────────────────────

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = $"{RoleNames.Administrator},{RoleNames.Organizer}")]
    public async Task<IActionResult> UploadImage(Guid id, [FromForm] UploadImageDto dto)
    {
        try
        {
            var url = await venueService.UploadImageAsync(dto.File, id);
            return Json(new { success = true, url });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = $"{RoleNames.Administrator},{RoleNames.Organizer}")]
    public async Task<IActionResult> DeleteImage(Guid id)
    {
        try
        {
            await venueService.DeleteImageAsync(id);
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
}
