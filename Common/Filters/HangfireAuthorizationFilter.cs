using Hangfire.Dashboard;
using MiniEventTicketing.Common.Constants;

namespace MiniEventTicketing.Common.Filters;

public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();

        // Cho phép nếu là Administrator
        if (httpContext.User.Identity?.IsAuthenticated == true &&
            httpContext.User.IsInRole(RoleNames.Administrator))
        {
            return true;
        }

        // Cho phép localhost trong môi trường Development để tiện debug
        var isLocal = httpContext.Connection.RemoteIpAddress?.ToString() == "127.0.0.1" ||
                      httpContext.Connection.RemoteIpAddress?.ToString() == "::1" ||
                      httpContext.Request.Host.Host == "localhost";

        return isLocal;
    }
}
