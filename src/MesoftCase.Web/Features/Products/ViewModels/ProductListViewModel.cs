using MesoftCase.Application.Products.Dtos;

namespace MesoftCase.Web.Features.Products.ViewModels;

public sealed record ProductListViewModel(
    ProductSearchResultDto SearchResult,
    string? ErrorMessage)
{
    public IReadOnlyList<ProductSummaryDto> Products => SearchResult.Products;

    public ProductFilterOptionsDto Filters => SearchResult.Filters;

    public ProductSearchQuery Query => SearchResult.Query;

    public bool HasProducts => Products.Count > 0;

    public bool HasActiveFilters => Query.HasActiveFilters;

    public bool HasPagination => SearchResult.HasPagination;

    public int Page => SearchResult.Page;

    public int PageSize => SearchResult.PageSize;

    public int TotalPages => SearchResult.TotalPages;

    public bool HasPreviousPage => SearchResult.HasPreviousPage;

    public bool HasNextPage => SearchResult.HasNextPage;

    public static ProductListViewModel Empty(ProductSearchQuery query, string? errorMessage)
    {
        return new ProductListViewModel(ProductSearchResultDto.Empty(query), errorMessage);
    }
}
