using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace MiniEventTicketing.Controllers;

public class HomeController : Controller
{
    // GET: /
    public IActionResult Index()
    {
        return View();
    }

    // Xử lý Exception (500)
    [Route("Home/Error")]
    public IActionResult Error()
    {
        // Có thể lấy thông tin exception để ghi log
        var exception = HttpContext.Features.Get<IExceptionHandlerFeature>();

        Log.Error(exception?.Error, "Unhandled exception");

        return View();
    }

    // Xử lý Status Code (404, 403, ...)
    [Route("Home/StatusCode")]
    public new IActionResult StatusCode(int code)
    {
        // 1. If we passed a custom ProblemDetails from Minimal API via HttpContext.Items
        if (HttpContext.Items.TryGetValue("ProblemDetails", out var existingProblem))
        {
            return View("ProblemDetails", existingProblem);
        }

        // 2. Otherwise, generate a generic ProblemDetails for this status code
        var statusCodeReExecuteFeature = HttpContext.Features.Get<Microsoft.AspNetCore.Diagnostics.IStatusCodeReExecuteFeature>();
        var originalPath = statusCodeReExecuteFeature?.OriginalPath ?? HttpContext.Request.Path;

        var problemDetails = new Microsoft.AspNetCore.Mvc.ProblemDetails
        {
            Status = code,
            Title = code == 404 ? "Không tìm thấy đường dẫn" : "Đã xảy ra lỗi",
            Detail = code == 404 ? $"Đường dẫn '{originalPath}' không tồn tại hoặc tham số không hợp lệ." : "Có lỗi xảy ra trong quá trình xử lý.",
            Instance = originalPath
        };
        
        problemDetails.Extensions["traceId"] = HttpContext.TraceIdentifier;
        problemDetails.Extensions["timestamp"] = DateTimeOffset.UtcNow.ToString("dd/MM/yyyy HH:mm:ss");

        return View("ProblemDetails", problemDetails);
    }
}
