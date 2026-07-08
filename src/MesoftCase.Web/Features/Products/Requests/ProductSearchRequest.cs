using MesoftCase.Application.Products.Dtos;

namespace MesoftCase.Web.Features.Products.Requests;

public sealed class ProductSearchRequest
{
    private const int CatalogPageSize = 6;

    public string? Q { get; init; }

    public string? Category { get; init; }

    public string? Color { get; init; }

    public int? MemoryGb { get; init; }

    public int? StorageGb { get; init; }

    public bool InStockOnly { get; init; }

    public string? Sort { get; init; }

    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = CatalogPageSize;

    public ProductSearchQuery ToQuery()
    {
        return new ProductSearchQuery(
            Q,
            Category,
            Color,
            MemoryGb,
            StorageGb,
            InStockOnly,
            ParseSort(Sort),
            Page,
            CatalogPageSize);
    }

    private static ProductSortOption ParseSort(string? value)
    {
        return Enum.TryParse<ProductSortOption>(value, ignoreCase: true, out var sort) &&
            Enum.IsDefined(typeof(ProductSortOption), sort)
            ? sort
            : ProductSortOption.PriceAsc;
    }
}
