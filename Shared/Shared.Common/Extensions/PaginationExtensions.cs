using Shared.Common.Dtos;

namespace Shared.Common.Extensions;

public static class PaginationExtensions
{
    public static PagedResult<T> ToPagedResult<T>(
        this IEnumerable<T> source,
        int page,
        int pageSize,
        int defaultPageSize = 20)
    {
        var normalizedPage = page <= 0 ? 1 : page;
        var normalizedPageSize = pageSize <= 0 ? defaultPageSize : pageSize;

        var materialized = source.ToList();
        var totalCount = materialized.Count;
        var items = materialized
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .ToList();

        return new PagedResult<T>
        {
            Items = items,
            TotalCount = totalCount,
            Page = normalizedPage,
            PageSize = normalizedPageSize
        };
    }
}
