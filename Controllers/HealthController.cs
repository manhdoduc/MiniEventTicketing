using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using MiniEventTicketing.Common.Constants;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MiniEventTicketing.Controllers;

/// <summary>
/// View-based health check endpoints — render HTML, không trả JSON.
/// Route: GET /health/live  |  GET /health/ready
/// </summary>
[Authorize(Roles = RoleNames.Administrator)]
[Route("health")]
public class HealthController(HealthCheckService healthCheckService) : Controller
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    // GET /health/live
    [HttpGet("live")]
    public Task<IActionResult> Live()
        => RunChecks(tag: "live", endpoint: "/health/live");

    // GET /health/ready
    [HttpGet("ready")]
    public Task<IActionResult> Ready()
        => RunChecks(tag: "ready", endpoint: "/health/ready");

    // ─── Shared ────────────────────────────────────────────────────────────────

    private async Task<IActionResult> RunChecks(string tag, string endpoint)
    {
        var report = await healthCheckService.CheckHealthAsync(
            r => r.Tags.Contains(tag));

        bool isHealthy = report.Status == HealthStatus.Healthy;

        Response.StatusCode = isHealthy
            ? StatusCodes.Status200OK
            : StatusCodes.Status503ServiceUnavailable;

        // Danh sách checks để View render cards
        var checkList = report.Entries.Select(e => new
        {
            Name        = e.Key,
            Status      = e.Value.Status.ToString(),
            Description = e.Value.Description ?? string.Empty,
            IsHealthy   = e.Value.Status == HealthStatus.Healthy,
            DurationMs  = e.Value.Duration.TotalMilliseconds
        }).ToList();

        ViewBag.IsHealthy     = isHealthy;
        ViewBag.OverallStatus = report.Status.ToString();
        ViewBag.Endpoint      = endpoint;
        ViewBag.TotalDuration = report.TotalDuration.TotalMilliseconds;
        ViewBag.Checks        = checkList;

        // JSON tóm tắt cơ bản hiển thị trong View
        var summary = new
        {
            status    = report.Status.ToString(),
            endpoint,
            totalMs   = Math.Round(report.TotalDuration.TotalMilliseconds, 2),
            timestamp = DateTimeOffset.UtcNow,
            traceId   = HttpContext.TraceIdentifier,
            checks    = checkList.Select(c => new
            {
                name        = c.Name,
                status      = c.Status,
                description = c.Description
            })
        };

        ViewBag.JsonPayload = JsonSerializer.Serialize(summary, _jsonOptions);

        return View("HealthDetail");
    }
}
