using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Common.Constants;
using MiniEventTicketing.Data;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.Models;
using MiniEventTicketing.ViewModels.SecurityLog;

namespace MiniEventTicketing.Controllers;

[Authorize(Policy = PolicyNames.CanViewAuditLogs)] // Tái sử dụng policy cho Admin
public class SecurityLogsController(
    ISecurityLogService securityLogService,
    ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index(SecurityLogFilterViewModel filter)
    {
        // Lấy danh sách users để đổ vào dropdown filter (chỉ lấy user có trong log hoặc tất cả tùy logic, ở đây lấy tất cả)
        var users = await dbContext.Users.Select(u => new { u.Id, Name = u.FullName ?? u.UserName }).ToListAsync();
        ViewBag.UserList = new SelectList(users, "Id", "Name", filter.UserId);

        var logs = await securityLogService.GetFilteredAsync(
            filter.UserId, 
            filter.LogAction, 
            filter.Result, 
            filter.FromDate, 
            filter.ToDate);

        filter.Logs = logs;

        return View(filter);
    }
}
