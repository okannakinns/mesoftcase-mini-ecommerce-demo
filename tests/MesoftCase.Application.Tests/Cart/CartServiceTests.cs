using MesoftCase.Application.Cart;
using MesoftCase.Application.Cart.Contracts;
using MesoftCase.Application.Cart.Dtos;
using MesoftCase.Application.Cart.Services;
using MesoftCase.Application.Products.Contracts;
using MesoftCase.Domain.Cart;
using MesoftCase.Domain.Products;

namespace MesoftCase.Application.Tests.Cart;

public sealed class CartServiceTests
{
    private static readonly Guid ProductId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid VariantId = Guid.Parse("11111111-1111-1111-1111-111111111101");
    private static readonly Guid OtherProductId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid OtherVariantId = Guid.Parse("22222222-2222-2222-2222-222222222201");

    [Fact]
    public async Task AddAsync_WithValidVariant_CreatesCartItem()
    {
        var cartStore = new FakeCartStore();
        var service = CreateService(cartStore);

        var result = await service.AddAsync(new AddToCartCommand(ProductId, VariantId, 2));

        Assert.True(result.IsSuccess);
        var item = Assert.Single(result.Data.Items);
        Assert.Equal(ProductId, item.ProductId);
        Assert.Equal(VariantId, item.VariantId);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(2, cartStore.Items.Single().Quantity);
    }

    [Fact]
    public async Task AddAsync_WithSameVariant_MergesQuantities()
    {
        var cartStore = new FakeCartStore();
        var service = CreateService(cartStore);

        await service.AddAsync(new AddToCartCommand(ProductId, VariantId, 2));
        var result = await service.AddAsync(new AddToCartCommand(ProductId, VariantId, 3));

        Assert.True(result.IsSuccess);
        var item = Assert.Single(result.Data.Items);
        Assert.Equal(5, item.Quantity);
        Assert.Single(cartStore.Items);
    }

    [Fact]
    public async Task AddAsync_WhenFinalQuantityExceedsStock_ReturnsFailure()
    {
        var cartStore = new FakeCartStore([new CartItem(ProductId, VariantId, 4)]);
        var service = CreateService(cartStore);

        var result = await service.AddAsync(new AddToCartCommand(ProductId, VariantId, 2));

        Assert.True(result.IsFailure);
        Assert.Equal(CartErrors.InsufficientStock(5), result.Error);
        Assert.Equal(4, cartStore.Items.Single().Quantity);
    }

    [Fact]
    public async Task AddAsync_WithInvalidProduct_ReturnsFailure()
    {
        var cartStore = new FakeCartStore();
        var service = CreateService(cartStore);

        var result = await service.AddAsync(new AddToCartCommand(Guid.NewGuid(), VariantId, 1));

        Assert.True(result.IsFailure);
        Assert.Equal(CartErrors.InvalidProduct, result.Error);
        Assert.Empty(cartStore.Items);
    }

    [Fact]
    public async Task AddAsync_WithVariantFromAnotherProduct_ReturnsFailure()
    {
        var cartStore = new FakeCartStore();
        var service = CreateService(cartStore);

        var result = await service.AddAsync(new AddToCartCommand(ProductId, OtherVariantId, 1));

        Assert.True(result.IsFailure);
        Assert.Equal(CartErrors.VariantMismatch, result.Error);
        Assert.Empty(cartStore.Items);
    }

    [Fact]
    public async Task GetCartAsync_CalculatesTotalsFromServerSideVariantPrices()
    {
        var cartStore = new FakeCartStore([new CartItem(ProductId, VariantId, 3)]);
        var service = CreateService(cartStore);

        var result = await service.GetCartAsync();

        Assert.True(result.IsSuccess);
        var item = Assert.Single(result.Data.Items);
        Assert.Equal(42_999m, item.UnitPrice);
        Assert.Equal(128_997m, item.LineTotal);
        Assert.Equal(128_997m, result.Data.Subtotal);
        Assert.Equal(result.Data.Subtotal, result.Data.GrandTotal);
    }

    [Fact]
    public async Task PurchaseAsync_WithCart_DecreasesStockAndClearsCart()
    {
        var cartStore = new FakeCartStore([new CartItem(ProductId, VariantId, 3)]);
        var productRepository = new FakeProductRepository(CreateProducts());
        var service = new CartService(cartStore, productRepository);

        var result = await service.PurchaseAsync();

        Assert.True(result.IsSuccess);
        Assert.Empty(cartStore.Items);
        Assert.Equal(2, productRepository.GetRemainingStock(VariantId));
    }

    [Fact]
    public async Task PurchaseAsync_WithEmptyCart_ReturnsFailure()
    {
        var cartStore = new FakeCartStore();
        var service = CreateService(cartStore);

        var result = await service.PurchaseAsync();

        Assert.True(result.IsFailure);
        Assert.Equal(CartErrors.EmptyCart, result.Error);
    }

    private static CartService CreateService(FakeCartStore cartStore)
    {
        return new CartService(cartStore, new FakeProductRepository(CreateProducts()));
    }

    private static IReadOnlyList<Product> CreateProducts()
    {
        var mainProduct = new Product(
            ProductId,
            "NovaBook Air 13",
            "novabook-air-13",
            "Short description",
            "Long description",
            "Ultrabook",
            [
                new ProductVariant(
                    VariantId,
                    ProductId,
                    "NBA13-SLV-16-512",
                    "Silver",
                    "#d8dbe0",
                    16,
                    512,
                    42_999m,
                    5,
                    "/images/products/novabook-air-silver.svg")
            ]);

        var otherProduct = new Product(
            OtherProductId,
            "NovaBook Pro 14",
            "novabook-pro-14",
            "Short description",
            "Long description",
            "Performance Laptop",
            [
                new ProductVariant(
                    OtherVariantId,
                    OtherProductId,
                    "NBP14-SLV-18-512",
                    "Silver",
                    "#d8dbe0",
                    18,
                    512,
                    64_999m,
                    4,
                    "/images/products/novabook-pro-silver.svg")
            ]);

        return [mainProduct, otherProduct];
    }

    private sealed class FakeProductRepository : IProductRepository
    {
        private readonly IReadOnlyList<Product> _products;
        private readonly Dictionary<Guid, int> _stockByVariantId;

        public FakeProductRepository(IReadOnlyList<Product> products)
        {
            _products = products;
            _stockByVariantId = products
                .SelectMany(product => product.Variants)
                .ToDictionary(variant => variant.Id, variant => variant.Stock);
        }

        public Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(CloneProducts());
        }

        public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(CloneProducts().FirstOrDefault(product => product.Id == id));
        }

        public Task<bool> TryDecreaseStockAsync(
            IReadOnlyDictionary<Guid, int> quantitiesByVariantId,
            CancellationToken cancellationToken = default)
        {
            if (quantitiesByVariantId.Count == 0)
            {
                return Task.FromResult(false);
            }

            foreach (var (variantId, quantity) in quantitiesByVariantId)
            {
                if (!_stockByVariantId.TryGetValue(variantId, out var stock) || quantity <= 0 || quantity > stock)
                {
                    return Task.FromResult(false);
                }
            }

            foreach (var (variantId, quantity) in quantitiesByVariantId)
            {
                _stockByVariantId[variantId] -= quantity;
            }

            return Task.FromResult(true);
        }

        public int GetRemainingStock(Guid variantId)
        {
            return _stockByVariantId[variantId];
        }

        private IReadOnlyList<Product> CloneProducts()
        {
            return _products
                .Select(product => new Product(
                    product.Id,
                    product.Name,
                    product.Slug,
                    product.ShortDescription,
                    product.Description,
                    product.Category,
                    product.Variants.Select(variant => new ProductVariant(
                        variant.Id,
                        variant.ProductId,
                        variant.Sku,
                        variant.ColorName,
                        variant.ColorHex,
                        variant.MemoryGb,
                        variant.StorageGb,
                        variant.Price,
                        _stockByVariantId[variant.Id],
                        variant.ImagePath))))
                .ToList();
        }
    }

    private sealed class FakeCartStore : ICartStore
    {
        private List<CartItem> _items;

        public FakeCartStore(IEnumerable<CartItem>? items = null)
        {
            _items = items?.ToList() ?? [];
        }

        public IReadOnlyList<CartItem> Items => _items;

        public Task<IReadOnlyList<CartItem>> GetItemsAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<CartItem>>(_items);
        }

        public Task SaveItemsAsync(IReadOnlyList<CartItem> items, CancellationToken cancellationToken = default)
        {
            _items = items.ToList();
            return Task.CompletedTask;
        }

        public Task ClearAsync(CancellationToken cancellationToken = default)
        {
            _items.Clear();
            return Task.CompletedTask;
        }
    }
}
