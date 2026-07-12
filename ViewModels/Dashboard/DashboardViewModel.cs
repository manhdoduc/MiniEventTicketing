namespace MiniEventTicketing.ViewModels.Dashboard;

public class DashboardViewModel
{
    public VenueStats Venues { get; set; } = new();
    public EventStats Events { get; set; } = new();
    public SecurityStats Security { get; set; } = new();
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
}

public class VenueStats
{
    public int Total { get; set; }
    public int Active { get; set; }
    public int SoftDeleted { get; set; }
    public int CreatedOrUpdatedToday { get; set; }
}

public class EventStats
{
    public int Total { get; set; }
    public int Active { get; set; }
    public int SoftDeleted { get; set; }
    public int CreatedOrUpdatedToday { get; set; }
    public IReadOnlyList<EventSummaryRow> EventTable { get; set; } = [];
}

public class SecurityStats
{
    public int AccessDeniedToday { get; set; }
    public int SensitiveOpsToday { get; set; }
    public int UploadRejectedToday { get; set; }
}

public class EventSummaryRow
{
    public string EventCode { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string VenueName { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalSeats { get; set; }
    public int BookedSeats { get; set; }
    public string Status { get; set; } = null!;
}
