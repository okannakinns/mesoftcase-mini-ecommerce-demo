using System.Text.Json;
using MesoftCase.Application.Products.Contracts;
using MesoftCase.Domain.Products;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MesoftCase.Infrastructure.Products;

public sealed class JsonProductRepository : IProductRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly object _stockLock = new();
    private readonly Dictionary<Guid, int> _purchasedQuantitiesByVariantId = [];
    private readonly string _filePath;
    private readonly ILogger<JsonProductRepository> _logger;

    public JsonProductRepository(IHostEnvironment environment, ILogger<JsonProductRepository> logger)
    {
        _filePath = Path.Combine(environment.ContentRootPath, "Data", "products.json");
        _logger = logger;
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var seedProducts = await ReadSeedProductsAsync(cancellationToken);
        Dictionary<Guid, int> purchasedSnapshot;

        lock (_stockLock)
        {
            purchasedSnapshot = new Dictionary<Guid, int>(_purchasedQuantitiesByVariantId);
        }

        return seedProducts.Select(seed => MapProduct(seed, purchasedSnapshot)).ToList();
    }

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var products = await GetAllAsync(cancellationToken);
        return products.FirstOrDefault(product => product.Id == id);
    }

    public async Task<bool> TryDecreaseStockAsync(
        IReadOnlyDictionary<Guid, int> quantitiesByVariantId,
        CancellationToken cancellationToken = default)
    {
        if (quantitiesByVariantId.Count == 0 || quantitiesByVariantId.Any(pair => pair.Value <= 0))
        {
            return false;
        }

        var seedProducts = await ReadSeedProductsAsync(cancellationToken);
        var seedStocks = seedProducts
            .SelectMany(product => product.Variants)
            .ToDictionary(variant => variant.Id, variant => variant.Stock);

        lock (_stockLock)
        {
            foreach (var (variantId, requestedQuantity) in quantitiesByVariantId)
            {
                if (!seedStocks.TryGetValue(variantId, out var seedStock))
                {
                    return false;
                }

                var alreadyPurchased = _purchasedQuantitiesByVariantId.GetValueOrDefault(variantId);
                var availableStock = seedStock - alreadyPurchased;
                if (requestedQuantity > availableStock)
                {
                    return false;
                }
            }

            foreach (var (variantId, requestedQuantity) in quantitiesByVariantId)
            {
                _purchasedQuantitiesByVariantId[variantId] =
                    _purchasedQuantitiesByVariantId.GetValueOrDefault(variantId) + requestedQuantity;
            }

            return true;
        }
    }

    private async Task<IReadOnlyList<ProductSeed>> ReadSeedProductsAsync(CancellationToken cancellationToken)
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                throw new FileNotFoundException("Product seed file was not found.", _filePath);
            }

            await using var stream = File.OpenRead(_filePath);
            var seedProducts = await JsonSerializer.DeserializeAsync<List<ProductSeed>>(
                stream,
                JsonOptions,
                cancellationToken) ?? [];

            return seedProducts;
        }
        catch (Exception exception) when (exception is IOException or JsonException or ArgumentException)
        {
            _logger.LogError(exception, "Failed to read product data from {FilePath}.", _filePath);
            throw;
        }
    }

    private static Product MapProduct(ProductSeed seed, IReadOnlyDictionary<Guid, int> purchasedQuantitiesByVariantId)
    {
        var variants = seed.Variants.Select(variant => new ProductVariant(
            variant.Id,
            variant.ProductId,
            variant.Sku,
            variant.ColorName,
            variant.ColorHex,
            variant.MemoryGb,
            variant.StorageGb,
            variant.Price,
            Math.Max(0, variant.Stock - purchasedQuantitiesByVariantId.GetValueOrDefault(variant.Id)),
            variant.ImagePath));

        return new Product(
            seed.Id,
            seed.Name,
            seed.Slug,
            seed.ShortDescription,
            seed.Description,
            seed.Category,
            variants);
    }

    private sealed class ProductSeed
    {
        public Guid Id { get; init; }

        public string Name { get; init; } = string.Empty;

        public string Slug { get; init; } = string.Empty;

        public string ShortDescription { get; init; } = string.Empty;

        public string Description { get; init; } = string.Empty;

        public string Category { get; init; } = string.Empty;

        public List<ProductVariantSeed> Variants { get; init; } = [];
    }

    private sealed class ProductVariantSeed
    {
        public Guid Id { get; init; }

        public Guid ProductId { get; init; }

        public string Sku { get; init; } = string.Empty;

        public string ColorName { get; init; } = string.Empty;

        public string ColorHex { get; init; } = string.Empty;

        public int MemoryGb { get; init; }

        public int StorageGb { get; init; }

        public decimal Price { get; init; }

        public int Stock { get; init; }

        public string ImagePath { get; init; } = string.Empty;
    }
}
