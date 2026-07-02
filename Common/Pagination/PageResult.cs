namespace MiniEventTicketing.Common.Pagination;

public class PageResult<T>
{
    public IEnumerable<T> Data { get; set; } = [];
    public PaginationMetaData Metadata { get; set; } = new();
}