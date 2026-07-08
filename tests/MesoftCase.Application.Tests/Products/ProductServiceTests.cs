using MesoftCase.Application.Products.Dtos;
using MesoftCase.Application.Products.Contracts;
using MesoftCase.Application.Products.Services;
using MesoftCase.Domain.Products;

namespace MesoftCase.Application.Tests.Products;

public sealed class ProductServiceTests
{
    private static readonly Guid AirProductId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid AirSilverVariantId = Guid.Parse("11111111-1111-1111-1111-111111111101");
    private static readonly Guid ProProductId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid ProSilverVariantId = Guid.Parse("22222222-2222-2222-2222-222222222201");
    private static readonly Guid ProBlackVariantId = Guid.Parse("22222222-2222-2222-2222-222222222204");
    private static readonly Guid OutletProductId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly Guid OutletVariantId = Guid.Parse("33333333-3333-3333-3333-333333333301");

    [Fact]
    public async Task SearchProductsAsync_WithTerm_FiltersByProductText()
    {
        var service = CreateService();

        var result = await service.SearchProductsAsync(new ProductSearchQuery(
            "pro",
            null,
            null,
            null,
            null,
            false,
            ProductSortOption.PriceAsc));

        Assert.True(result.IsSuccess);
        var product = Assert.Single(result.Data.Products);
        Assert.Equal("NovaBook Pro 14", product.Name);
        Assert.Equal(3, result.Data.TotalCount);
        Assert.Equal(1, result.Data.FilteredCount);
    }

    [Fact]
    public async Task SearchProductsAsync_WithVariantFilters_UsesMatchingVariantForSummary()
    {
        var service = CreateService();

        var result = await service.SearchProductsAsync(new ProductSearchQuery(
            null,
            null,
            "Space Black",
            36,
            1024,
            false,
            ProductSortOption.PriceAsc));

        Assert.True(result.IsSuccess);
        var product = Assert.Single(result.Data.Products);
        Assert.Equal(ProProductId, product.Id);
        Assert.Equal(ProBlackVariantId, product.PreferredVariantId);
        Assert.Equal(84_999m, product.StartingPrice);
        Assert.Equal(1, product.AvailableColorCount);
    }

    [Fact]
    public async Task SearchProductsAsync_WithInStockOnly_ExcludesProductsWithoutStock()
    {
        var service = CreateService();

        var result = await service.SearchProductsAsync(new ProductSearchQuery(
            null,
            null,
            null,
            null,
            null,
            true,
            ProductSortOption.PriceAsc));

        Assert.True(result.IsSuccess);
        Assert.Equal(3, result.Data.TotalCount);
        Assert.Equal(2, result.Data.FilteredCount);
        Assert.DoesNotContain(result.Data.Products, product => product.Id == OutletProductId);
    }

    [Fact]
    public async Task SearchProductsAsync_WithPaging_ReturnsRequestedPage()
    {
        var service = CreateService();

        var result = await service.SearchProductsAsync(new ProductSearchQuery(
            null,
            null,
            null,
            null,
            null,
            false,
            ProductSortOption.PriceAsc,
            Page: 2,
            PageSize: 1));

        Assert.True(result.IsSuccess);
        var product = Assert.Single(result.Data.Products);
        Assert.Equal(AirProductId, product.Id);
        Assert.Equal(2, result.Data.Page);
        Assert.Equal(1, result.Data.PageSize);
        Assert.Equal(3, result.Data.TotalPages);
        Assert.True(result.Data.HasPreviousPage);
        Assert.True(result.Data.HasNextPage);
    }

    private static ProductService CreateService()
    {
        return new ProductService(new FakeProductRepository(CreateProducts()));
    }

    private static IReadOnlyList<Product> CreateProducts()
    {
        return
        [
            new Product(
                AirProductId,
                "NovaBook Air 13",
                "novabook-air-13",
                "Light ultrabook",
                "Portable daily laptop",
                "Ultrabook",
                [
                    new ProductVariant(
                        AirSilverVariantId,
                        AirProductId,
                        "NBA13-SLV-16-512",
                        "Silver",
                        "#d8dbe0",
                        16,
                        512,
                        42_999m,
                        7,
                        "/images/products/novabook-air-silver.svg")
                ]),
            new Product(
                ProProductId,
                "NovaBook Pro 14",
                "novabook-pro-14",
                "Performance laptop",
                "Professional workflows",
                "Performance Laptop",
                [
                    new ProductVariant(
                        ProSilverVariantId,
                        ProProductId,
                        "NBP14-SLV-18-512",
                        "Silver",
                        "#d8dbe0",
                        18,
                        512,
                        64_999m,
                        6,
                        "/images/products/novabook-pro-silver.svg"),
                    new ProductVariant(
                        ProBlackVariantId,
                        ProProductId,
                        "NBP14-BLK-36-1024",
                        "Space Black",
                        "#1f2228",
                        36,
                        1024,
                        84_999m,
                        1,
                        "/images/products/novabook-pro-space-black.svg")
                ]),
            new Product(
                OutletProductId,
                "NovaBook Outlet 13",
                "novabook-outlet-13",
                "Previous generation demo unit",
                "Out of stock example",
                "Outlet",
                [
                    new ProductVariant(
                        OutletVariantId,
                        OutletProductId,
                        "NBO13-MID-8-256",
                        "Midnight",
                        "#30343b",
                        8,
                        256,
                        29_999m,
                        0,
                        "/images/products/novabook-air-midnight.svg")
                ])
        ];
    }

    private sealed class FakeProductRepository : IProductRepository
    {
        private readonly IReadOnlyList<Product> _products;

        public FakeProductRepository(IReadOnlyList<Product> products)
        {
            _products = products;
        }

        public Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_products);
        }

        public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_products.FirstOrDefault(product => product.Id == id));
        }

        public Task<bool> TryDecreaseStockAsync(
            IReadOnlyDictionary<Guid, int> quantitiesByVariantId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(false);
        }
    }
}
