using Microsoft.EntityFrameworkCore;
using MiniEventTicketing.Common.Pagination;

namespace MiniEventTicketing.Common;
public static class QueryableExtension
{
    public static async Task<PageResult<T>> ToPageResultAsync<T>(
        this IQueryable<T> source,
        PaginationParameters paginationParameters)
    {
        var totalCount = await source.CountAsync();
        var item = await source
            .Skip((paginationParameters.PageNumber - 1) * paginationParameters.PageSize)
            .Take(paginationParameters.PageSize)
            .ToListAsync();

        var totalPages = (int)Math.Ceiling(totalCount / (double)paginationParameters.PageSize);

        var metadata = new PaginationMetaData
        {
            CurrentPage = paginationParameters.PageNumber,
            PageSize = paginationParameters.PageSize,
            TotalCount = totalCount,
            TotalPage = totalPages,
            HasNext = paginationParameters.PageNumber < totalPages,
            HasPrevious = paginationParameters.PageNumber > 1
        };

        return new PageResult<T>
        {
            Data = item,
            Metadata = metadata
        };
    }
}