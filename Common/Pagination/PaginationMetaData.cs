namespace MiniEventTicketing.Common.Pagination;

public class PaginationMetaData
{
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPage { get; set; }
    public bool HasNext { get; set; }
    public bool HasPrevious { get; set; }

}