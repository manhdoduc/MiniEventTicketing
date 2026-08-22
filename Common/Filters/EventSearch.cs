using MiniEventTicketing.Common.Pagination;
using MiniEventTicketing.Enums;

namespace MiniEventTicketing.Common.Filters;

public class EventSearch : PaginationParameters
{
    private static readonly string[] AllowedSortColumns = ["StartDate", "Title", "EndDate", "CreatedAt"];
    private string _sortBy = "StartDate";

    public string? Keyword { get; set; }    
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public EventStatus? Status { get; set; }
    public Guid? VenueId { get; set; }
    public Guid? OrganizerId { get; set; }  

    public string SortBy
    {
        get => _sortBy;
        set => _sortBy = !string.IsNullOrWhiteSpace(value) && AllowedSortColumns.Contains(value, StringComparer.OrdinalIgnoreCase)
            ? value
            : "StartDate";
    }

    public bool Descending { get; set; } = false;
}