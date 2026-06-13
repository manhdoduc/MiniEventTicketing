namespace MiniEventTicketing.ViewModels.DataHealth;

public class DataHealthViewModel
{
    // ── Migration ──────────────────────────────────────────────────────────────
    public List<string> AppliedMigrations { get; set; } = [];
    public List<string> PendingMigrations { get; set; } = [];
    public bool HasPendingMigrations => PendingMigrations.Count > 0;

    // ── Seed Data ──────────────────────────────────────────────────────────────
    public int VenueCount { get; set; }
    public int EventCount { get; set; }
    public int TicketTypeCount { get; set; }
    public int BookingCount { get; set; }
    public int RoleCount { get; set; }
    public bool HasSeedData => VenueCount > 0 || EventCount > 0 || RoleCount > 0;

    // ── Tracking vs No-Tracking Demo ───────────────────────────────────────────
    public TrackingDemoResult TrackingDemo { get; set; } = new();
}

public class TrackingDemoResult
{
    /// <summary>Query dùng tracking (mặc định EF Core) — có thể detect thay đổi</summary>
    public string TrackingQuery { get; set; } = string.Empty;
    public long TrackingElapsedMs { get; set; }
    public int TrackingEntityCount { get; set; }
    public bool IsTracked { get; set; }

    /// <summary>Query dùng AsNoTracking() — nhanh hơn, dùng cho read-only</summary>
    public string NoTrackingQuery { get; set; } = string.Empty;
    public long NoTrackingElapsedMs { get; set; }
    public int NoTrackingEntityCount { get; set; }
    public bool IsNoTracked { get; set; }
}
