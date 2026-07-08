namespace MesoftCase.Application.Common.Pagination;

public static class PaginationExtensions
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 6;
    public const int MaxPageSize = 24;

    public static PagedResult<T> ToPagedResult<T>(
        this IEnumerable<T> source,
        int page,
        int pageSize)
    {
        ArgumentNullException.ThrowIfNull(source);

        var safePage = Math.Max(DefaultPage, page);
        var safePageSize = Math.Clamp(pageSize, 1, MaxPageSize);
        var items = source as IReadOnlyList<T> ?? source.ToList();
        var totalItems = items.Count;
        var totalPages = totalItems == 0
            ? 0
            : (int)Math.Ceiling((double)totalItems / safePageSize);

        if (totalPages > 0)
        {
            safePage = Math.Min(safePage, totalPages);
        }

        var pagedItems = items
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .ToList();

        return new PagedResult<T>(
            pagedItems,
            safePage,
            safePageSize,
            totalItems);
    }
}
