using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniEventTicketing.Enums;
using MiniEventTicketing.Interfaces;

namespace MiniEventTicketing.Controllers;

[Authorize(Roles = RoleNames.Administrator)]
public class DashboardController(IDashboardService dashboardService) : Controller
{
    // GET: /Dashboard
    public async Task<IActionResult> Index()
    {
        var vm = await dashboardService.GetDashboardAsync();
        return View(vm);
    }
}
