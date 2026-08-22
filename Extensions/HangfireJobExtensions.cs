using Hangfire;
using Microsoft.AspNetCore.Builder;
using MiniEventTicketing.Common.Filters;
using MiniEventTicketing.Interfaces.Services;

namespace MiniEventTicketing.Extensions;

public static class HangfireJobExtensions
{
    public static IApplicationBuilder UseCustomHangfire(this IApplicationBuilder app)
    {
        app.UseHangfireDashboard("/hangfire", new DashboardOptions
        {
            DashboardTitle = "Mini Ticketing - Background Jobs",
            Authorization = new[] { new HangfireAuthorizationFilter() }
        });

        // 1. Quét và tự động hủy đơn đặt vé quá hạn mỗi 1 phút
        RecurringJob.AddOrUpdate<ITicketingBackgroundService>(
            "cancel-expired-bookings",
            service => service.ProcessExpiredBookingsAsync(),
            Cron.Minutely());

        // 2. Quét và dọn dẹp các sự kiện hết hạn / đã hủy sau 1 ngày (chạy mỗi giờ)
        RecurringJob.AddOrUpdate<ITicketingBackgroundService>(
            "cleanup-expired-events",
            service => service.ProcessExpiredAndCancelledEventsAsync(),
            Cron.Hourly());

        return app;
    }
}
