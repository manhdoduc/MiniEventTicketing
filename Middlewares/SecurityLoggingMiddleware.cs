using Microsoft.AspNetCore.Http;
using MiniEventTicketing.Data;
using MiniEventTicketing.Models;
using System.Security.Claims;
using System.Text.Json;

namespace MiniEventTicketing.Middlewares;

public class SecurityLoggingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ApplicationDbContext dbContext)
    {
        await next(context);

        // Bắt lỗi AccessDenied: Hoặc là trả về 403, hoặc là CookieAuth tự động Redirect (302) sang trang AccessDenied
        bool isAccessDenied = context.Response.StatusCode == StatusCodes.Status403Forbidden ||
                              (context.Response.StatusCode == StatusCodes.Status302Found && 
                               context.Response.Headers.Location.ToString().Contains("AccessDenied"));

        if (isAccessDenied)
        {
            var user = context.User;
            var userIdStr = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            _ = Guid.TryParse(userIdStr, out var userId);

            var log = new SecurityLog
            {
                Action = "AccessDenied",
                Result = "Failed",
                IpAddress = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown",
                Details = $"User attempted to access restricted path: {context.Request.Path}",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId != Guid.Empty ? userId : null
            };

            dbContext.SecurityLogs.Add(log);
            await dbContext.SaveChangesAsync();
        }
    }
}
