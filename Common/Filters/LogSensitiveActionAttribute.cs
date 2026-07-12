using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using MiniEventTicketing.Data;
using MiniEventTicketing.Models;
using System.Security.Claims;
using System.Text.Json;

namespace MiniEventTicketing.Common.Filters;

public class LogSensitiveActionAttribute : ActionFilterAttribute
{
    private readonly string _actionName;

    public LogSensitiveActionAttribute(string actionName)
    {
        _actionName = actionName;
    }

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var executedContext = await next();

        // Chỉ log nếu action không trả về lỗi (hoặc tùy theo logic bạn muốn log cả lỗi)
        if (executedContext.Exception == null)
        {
            var dbContext = context.HttpContext.RequestServices.GetRequiredService<ApplicationDbContext>();
            var user = context.HttpContext.User;
            var userIdStr = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            _ = Guid.TryParse(userIdStr, out var userId);

            // Bỏ qua log file upload params nếu quá to (ví dụ model Event) 
            var args = context.ActionArguments
                .Where(a => a.Value != null && !(a.Value is Microsoft.AspNetCore.Http.IFormFile))
                .ToDictionary(a => a.Key, a => a.Value);

            string detailsStr;
            try
            {
                detailsStr = JsonSerializer.Serialize(args, new JsonSerializerOptions 
                { 
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles,
                    WriteIndented = true
                });
            }
            catch (Exception ex)
            {
                detailsStr = "Lỗi khi serialize tham số: " + ex.Message;
            }

            var log = new SecurityLog
            {
                Action = $"SensitiveOp:{_actionName}",
                Result = "Success",
                IpAddress = context.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown",
                Details = detailsStr,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId != Guid.Empty ? userId : null
            };

            dbContext.SecurityLogs.Add(log);
            await dbContext.SaveChangesAsync();
        }
    }
}
