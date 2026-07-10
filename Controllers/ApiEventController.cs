using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniEventTicketing.Common.Constants;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MiniEventTicketing.Controllers;

/// <summary>
/// Route: GET /api/event/{id}
/// Luôn trả về HTML View hiển thị JSON (cả khi tìm thấy hoặc không tìm thấy).
/// </summary>
[Authorize(Roles = RoleNames.Administrator)]
[Route("api/event")]
public class ApiEventController(IEventService eventService) : Controller
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    // GET /api/event/{id}
    // Không dùng :Guid constraint để tránh routing 404 khi GUID sai định dạng
    [HttpGet("{id}")]
    public async Task<IActionResult> Detail(string id)
    {
        // 1. Validate GUID format
        if (!Guid.TryParse(id, out var guid))
        {
            return ProblemView(
                type:      "https://example.com/problems/invalid-id",
                title:     "Invalid ID format",
                detail:    $"'{id}' is not a valid GUID.",
                status:    StatusCodes.Status400BadRequest);
        }

        // 2. Lookup event
        var eventVm = await eventService.GetByIdAsync(guid);

        if (eventVm == null)
        {
            return ProblemView(
                type:   "https://example.com/problems/event-not-found",
                title:  "Event not found",
                detail: $"The event with id '{guid}' was not found.",
                status: StatusCodes.Status404NotFound);
        }

        // 3. Found — build success payload
        var payload = new
        {
            id            = eventVm.Id,
            eventCode     = eventVm.EventCode,
            title         = eventVm.Title,
            description   = eventVm.Description,
            bannerUrl     = eventVm.BannerUrl,
            venueId       = eventVm.VenueId,
            venueName     = eventVm.VenueName,
            venueCity     = eventVm.VenueCity,
            organizerName = eventVm.OrganizerName,
            startDate     = eventVm.StartDate,
            endDate       = eventVm.EndDate,
            status        = eventVm.Status.ToString(),
            ticketTypes   = eventVm.TicketTypes.Select(t => new
            {
                id             = t.Id,
                name           = t.Name,
                description    = t.Description,
                price          = t.Price,
                totalSeats     = t.TotalSeats,
                availableSeats = t.AvailableSeats
            }),
            traceId   = HttpContext.TraceIdentifier,
            timestamp = DateTimeOffset.UtcNow
        };

        ViewBag.JsonPayload = JsonSerializer.Serialize(payload, _jsonOptions);
        ViewBag.IsError     = false;
        ViewBag.StatusCode  = 200;
        return View("EventDetail");
    }

    // ─── Helper ────────────────────────────────────────────────────────────────

    private IActionResult ProblemView(string type, string title, string detail, int status)
    {
        var problem = new
        {
            type,
            title,
            status,
            detail,
            instance  = HttpContext.Request.Path.Value,
            traceId   = HttpContext.TraceIdentifier,
            timestamp = DateTimeOffset.UtcNow
        };

        // Gán status code vào response nhưng không để middleware bắt lại
        // (UseWhen đã loại /api khỏi UseStatusCodePagesWithReExecute)
        Response.StatusCode = status;

        ViewBag.JsonPayload = JsonSerializer.Serialize(problem, _jsonOptions);
        ViewBag.IsError     = true;
        ViewBag.StatusCode  = status;
        return View("EventDetail");
    }
}
