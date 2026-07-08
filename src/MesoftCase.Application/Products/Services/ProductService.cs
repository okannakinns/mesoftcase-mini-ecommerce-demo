using System.Globalization;
using MesoftCase.Application.Common.Pagination;
using MesoftCase.Application.Common.Results;
using MesoftCase.Application.Products.Contracts;
using MesoftCase.Application.Products.Dtos;
using MesoftCase.Domain.Products;

namespace MesoftCase.Application.Products.Services;

public sealed class ProductService : IProductService
{
    private static readonly CompareInfo TurkishCompareInfo = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;
    private const CompareOptions SearchCompareOptions = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;

    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result<IReadOnlyList<ProductSummaryDto>>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        var result = await SearchProductsAsync(ProductSearchQuery.Empty, cancellationToken);
        return result.IsSuccess
            ? Result<IReadOnlyList<ProductSummaryDto>>.Success(result.Data.Products)
            : Result<IReadOnlyList<ProductSummaryDto>>.Failure(result.Error);
    }

    public async Task<Result<ProductSearchResultDto>> SearchProductsAsync(
        ProductSearchQuery query,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var normalizedQuery = (query ?? ProductSearchQuery.Empty).Normalize();
            var products = await _productRepository.GetAllAsync(cancellationToken);
            var productList = products.ToList();
            var filters = BuildFilterOptions(productList);
            var summaries = productList
                .Where(product => MatchesProduct(product, normalizedQuery))
                .Select(product => MapSummary(product, normalizedQuery))
                .ToList();

            var sortedSummaries = SortSummaries(summaries, normalizedQuery.Sort)
                .ToList();
            var pagedSummaries = sortedSummaries.ToPagedResult(
                normalizedQuery.Page,
                normalizedQuery.PageSize);

            var searchResult = new ProductSearchResultDto(
                pagedSummaries.Items,
                filters,
                normalizedQuery with
                {
                    Page = pagedSummaries.Page,
                    PageSize = pagedSummaries.PageSize
                },
                productList.Count,
                pagedSummaries.TotalItems,
                pagedSummaries.Page,
                pagedSummaries.PageSize,
                pagedSummaries.TotalPages);

            return Result<ProductSearchResultDto>.Success(searchResult);
        }
        catch
        {
            return Result<ProductSearchResultDto>.Failure(ProductErrors.DataUnavailable);
        }
    }

    public async Task<Result<ProductDetailDto>> GetProductDetailsAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        if (productId == Guid.Empty)
        {
            return Result<ProductDetailDto>.Failure(ProductErrors.NotFound);
        }

        try
        {
            var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
            return product is null
                ? Result<ProductDetailDto>.Failure(ProductErrors.NotFound)
                : Result<ProductDetailDto>.Success(MapDetail(product));
        }
        catch
        {
            return Result<ProductDetailDto>.Failure(ProductErrors.DataUnavailable);
        }
    }

    public async Task<Result<ProductDetailDto>> GetProductDetailsBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return Result<ProductDetailDto>.Failure(ProductErrors.NotFound);
        }

        try
        {
            var products = await _productRepository.GetAllAsync(cancellationToken);
            var product = products.FirstOrDefault(candidate =>
                string.Equals(candidate.Slug, slug.Trim(), StringComparison.OrdinalIgnoreCase));

            return product is null
                ? Result<ProductDetailDto>.Failure(ProductErrors.NotFound)
                : Result<ProductDetailDto>.Success(MapDetail(product));
        }
        catch
        {
            return Result<ProductDetailDto>.Failure(ProductErrors.DataUnavailable);
        }
    }

    private static ProductSummaryDto MapSummary(Product product, ProductSearchQuery query)
    {
        var matchingVariants = GetMatchingVariants(product, query).ToList();
        var displayVariants = matchingVariants.Count > 0
            ? matchingVariants
            : product.Variants.ToList();
        var preferredVariant = displayVariants
            .OrderByDescending(variant => variant.IsInStock)
            .ThenBy(variant => variant.Price)
            .FirstOrDefault();

        return new ProductSummaryDto(
            product.Id,
            product.Name,
            product.Slug,
            product.ShortDescription,
            product.Category,
            displayVariants.Count == 0 ? 0m : displayVariants.Min(variant => variant.Price),
            displayVariants.Select(variant => variant.ColorName).Distinct(StringComparer.OrdinalIgnoreCase).Count(),
            displayVariants.Any(variant => variant.IsInStock),
            preferredVariant?.Id,
            preferredVariant?.ImagePath ?? "/images/products/fallback.svg");
    }

    private static ProductDetailDto MapDetail(Product product)
    {
        var variants = product.Variants
            .OrderBy(variant => variant.ColorName)
            .ThenBy(variant => variant.MemoryGb)
            .ThenBy(variant => variant.StorageGb)
            .Select(MapVariant)
            .ToList();

        return new ProductDetailDto(
            product.Id,
            product.Name,
            product.Slug,
            product.ShortDescription,
            product.Description,
            product.Category,
            variants);
    }

    private static ProductVariantDto MapVariant(ProductVariant variant)
    {
        return new ProductVariantDto(
            variant.Id,
            variant.ProductId,
            variant.Sku,
            variant.ColorName,
            variant.ColorHex,
            variant.MemoryGb,
            variant.StorageGb,
            variant.Price,
            variant.Stock,
            variant.ImagePath);
    }

    private static ProductFilterOptionsDto BuildFilterOptions(IReadOnlyList<Product> products)
    {
        var variants = products.SelectMany(product => product.Variants).ToList();

        return new ProductFilterOptionsDto(
            products
                .Select(product => product.Category)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(category => category, StringComparer.OrdinalIgnoreCase)
                .ToList(),
            variants
                .Select(variant => variant.ColorName)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(color => color, StringComparer.OrdinalIgnoreCase)
                .ToList(),
            variants
                .Select(variant => variant.MemoryGb)
                .Distinct()
                .OrderBy(memoryGb => memoryGb)
                .ToList(),
            variants
                .Select(variant => variant.StorageGb)
                .Distinct()
                .OrderBy(storageGb => storageGb)
                .ToList());
    }

    private static bool MatchesProduct(Product product, ProductSearchQuery query)
    {
        if (!string.IsNullOrWhiteSpace(query.Category) &&
            !EqualsText(product.Category, query.Category))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(query.Term) &&
            !MatchesSearchTerm(product, query.Term))
        {
            return false;
        }

        return GetMatchingVariants(product, query).Any();
    }

    private static IEnumerable<ProductSummaryDto> SortSummaries(
        IEnumerable<ProductSummaryDto> summaries,
        ProductSortOption sort)
    {
        return sort switch
        {
            ProductSortOption.PriceDesc => summaries
                .OrderByDescending(product => product.StartingPrice)
                .ThenBy(product => product.Name, StringComparer.OrdinalIgnoreCase),
            ProductSortOption.NameAsc => summaries
                .OrderBy(product => product.Name, StringComparer.OrdinalIgnoreCase)
                .ThenBy(product => product.StartingPrice),
            ProductSortOption.NameDesc => summaries
                .OrderByDescending(product => product.Name, StringComparer.OrdinalIgnoreCase)
                .ThenBy(product => product.StartingPrice),
            _ => summaries
                .OrderBy(product => product.StartingPrice)
                .ThenBy(product => product.Name, StringComparer.OrdinalIgnoreCase)
        };
    }

    private static IEnumerable<ProductVariant> GetMatchingVariants(Product product, ProductSearchQuery query)
    {
        IEnumerable<ProductVariant> variants = product.Variants;

        if (!string.IsNullOrWhiteSpace(query.Color))
        {
            variants = variants.Where(variant => EqualsText(variant.ColorName, query.Color));
        }

        if (query.MemoryGb.HasValue)
        {
            variants = variants.Where(variant => variant.MemoryGb == query.MemoryGb.Value);
        }

        if (query.StorageGb.HasValue)
        {
            variants = variants.Where(variant => variant.StorageGb == query.StorageGb.Value);
        }

        if (query.InStockOnly)
        {
            variants = variants.Where(variant => variant.IsInStock);
        }

        return variants;
    }

    private static bool MatchesSearchTerm(Product product, string term)
    {
        if (ContainsText(product.Name, term) ||
            ContainsText(product.ShortDescription, term) ||
            ContainsText(product.Description, term) ||
            ContainsText(product.Category, term))
        {
            return true;
        }

        return product.Variants.Any(variant =>
            ContainsText(variant.Sku, term) ||
            ContainsText(variant.ColorName, term) ||
            ContainsText(variant.ConfigurationLabel, term) ||
            ContainsText(variant.MemoryGb.ToString(CultureInfo.InvariantCulture), term) ||
            ContainsText(FormatStorage(variant.StorageGb), term));
    }

    private static bool ContainsText(string value, string term)
    {
        return TurkishCompareInfo.IndexOf(value, term, SearchCompareOptions) >= 0;
    }

    private static bool EqualsText(string value, string expected)
    {
        return string.Equals(value, expected, StringComparison.OrdinalIgnoreCase);
    }

    private static string FormatStorage(int storageGb)
    {
        return storageGb >= 1024 && storageGb % 1024 == 0
            ? $"{storageGb / 1024} TB"
            : $"{storageGb} GB";
    }
}
