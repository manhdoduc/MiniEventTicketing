using MiniEventTicketing.Common.fillter;
using MiniEventTicketing.Enums;
using MiniEventTicketing.Common.Pagination;

namespace MiniEventTicketing.Common.fillter;

public class EventSearch : PaginationParameters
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