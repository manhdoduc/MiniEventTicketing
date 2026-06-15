using MiniEventTicketing.Enums;

namespace MiniEventTicketing.Options;

public class EventSearch
{
    // Full-text
    public string? Keyword { get; set; }       // match Title + Description

    // Filter
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public EventStatus? Status { get; set; }
    public Guid? VenueId { get; set; }
    public Guid? OrganizerId { get; set; }   // chỉ dùng cho admin

    // Sort
    public string SortBy { get; set; } = "StartDate";  // StartDate | Title
    public bool Descending { get; set; } = false;
}