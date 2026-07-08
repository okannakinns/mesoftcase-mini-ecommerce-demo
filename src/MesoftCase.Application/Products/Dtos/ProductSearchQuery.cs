namespace MesoftCase.Application.Products.Dtos;

using MesoftCase.Application.Common.Pagination;

public sealed record ProductSearchQuery(
    string? Term,
    string? Category,
    string? Color,
    int? MemoryGb,
    int? StorageGb,
    bool InStockOnly,
    ProductSortOption Sort,
    int Page = PaginationExtensions.DefaultPage,
    int PageSize = PaginationExtensions.DefaultPageSize)
{
    public static ProductSearchQuery Empty { get; } = new(
        null,
        null,
        null,
        null,
        null,
        false,
        ProductSortOption.PriceAsc,
        PaginationExtensions.DefaultPage,
        PaginationExtensions.DefaultPageSize);

    public bool HasActiveFilters =>
        !string.IsNullOrWhiteSpace(Term) ||
        !string.IsNullOrWhiteSpace(Category) ||
        !string.IsNullOrWhiteSpace(Color) ||
        MemoryGb.HasValue ||
        StorageGb.HasValue ||
        InStockOnly;

    public ProductSearchQuery Normalize()
    {
        return this with
        {
            Term = NormalizeText(Term),
            Category = NormalizeText(Category),
            Color = NormalizeText(Color),
            MemoryGb = MemoryGb is > 0 ? MemoryGb : null,
            StorageGb = StorageGb is > 0 ? StorageGb : null,
            Page = Math.Max(PaginationExtensions.DefaultPage, Page),
            PageSize = Math.Clamp(PageSize, 1, PaginationExtensions.MaxPageSize)
        };
    }

    private static string? NormalizeText(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
