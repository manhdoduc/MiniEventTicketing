using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniEventTicketing.Common.Constants;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.ViewModels.AuditLog;

namespace MiniEventTicketing.Controllers;

[Authorize(Policy = PolicyNames.CanViewAuditLogs)]
public class AuditLogsController(IAuditLogService auditLogService) : Controller
{
    public async Task<IActionResult> Index(AuditLogFilterViewModel filter)
    {
        var logs = await auditLogService.GetFilteredAsync(filter.Type, filter.FromDate, filter.ToDate);
        filter.Logs = logs;
        
        return View(filter);
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var log = await auditLogService.GetByIdAsync(id);
        if (log == null) return NotFound();

        return View(log);
    }
}
