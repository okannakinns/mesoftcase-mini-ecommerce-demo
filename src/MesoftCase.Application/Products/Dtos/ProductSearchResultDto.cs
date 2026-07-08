namespace MesoftCase.Application.Products.Dtos;

public sealed record ProductSearchResultDto(
    IReadOnlyList<ProductSummaryDto> Products,
    ProductFilterOptionsDto Filters,
    ProductSearchQuery Query,
    int TotalCount,
    int FilteredCount,
    int Page,
    int PageSize,
    int TotalPages)
{
    public bool HasPreviousPage => Page > 1;

    public bool HasNextPage => Page < TotalPages;

    public bool HasPagination => TotalPages > 1;

    public static ProductSearchResultDto Empty(ProductSearchQuery query)
    {
        var normalizedQuery = query.Normalize();

        return new ProductSearchResultDto(
            [],
            ProductFilterOptionsDto.Empty,
            normalizedQuery,
            0,
            0,
            normalizedQuery.Page,
            normalizedQuery.PageSize,
            0);
    }
}
