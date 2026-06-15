using MiniEventTicketing.Enums;

namespace MiniEventTicketing.Options;

public class EventSearch
{
    public string? Keyword { get; set; }    
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public EventStatus? Status { get; set; }
    public Guid? VenueId { get; set; }
    public Guid? OrganizerId { get; set; }  
    public string SortBy { get; set; } = "StartDate"; 
    public bool Descending { get; set; } = false;
}