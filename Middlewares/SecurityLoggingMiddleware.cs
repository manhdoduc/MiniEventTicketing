using Microsoft.AspNetCore.Http;
using MiniEventTicketing.Interfaces.Services;
using System.Security.Claims;

namespace MiniEventTicketing.Middlewares;

public class SecurityLoggingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ISecurityLogService securityLogService)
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

            await securityLogService.LogAsync(
                action: "AccessDenied",
                result: "Failed",
                details: $"User attempted to access restricted path: {context.Request.Path}",
                userId: userId != Guid.Empty ? userId : null,
                ipAddress: context.Connection.RemoteIpAddress?.ToString() ?? "Unknown"
            );
        }
    }
}
