using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniEventTicketing.Common.Constants;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;

namespace MiniEventTicketing.Controllers;

//[Authorize(Policy = PolicyNames.CanAccessDashboard)]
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
