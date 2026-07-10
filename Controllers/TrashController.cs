using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Data;
using MiniEventTicketing.Models;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;

using MiniEventTicketing.ViewModels.Trash;
using MiniEventTicketing.Common.Constants;

namespace MiniEventTicketing.Controllers;

[Authorize(Roles = RoleNames.Administrator)]
public class TrashController(ITrashService trashService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var viewModel = new TrashIndexViewModel
        {
            DeletedEvents = await trashService.GetDeletedEventsAsync(),
            DeletedVenues = await trashService.GetDeletedVenuesAsync()
        };
        
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RestoreEvent(Guid id)
    {
        var result = await trashService.RestoreEventAsync(id);
        if (result)
        {
            TempData["Success"] = "Khôi phục sự kiện thành công.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForceDeleteEvent(Guid id)
    {
        var result = await trashService.ForceDeleteEventAsync(id);
        if (result)
        {
            TempData["Success"] = "Đã xóa vĩnh viễn sự kiện.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RestoreVenue(Guid id)
    {
        var result = await trashService.RestoreVenueAsync(id);
        if (result)
        {
            TempData["Success"] = "Khôi phục địa điểm thành công.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForceDeleteVenue(Guid id)
    {
        var result = await trashService.ForceDeleteVenueAsync(id);
        if (result)
        {
            TempData["Success"] = "Đã xóa vĩnh viễn địa điểm.";
        }
        return RedirectToAction(nameof(Index));
    }
}
