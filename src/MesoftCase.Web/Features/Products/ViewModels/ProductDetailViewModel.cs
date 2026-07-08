using MesoftCase.Application.Products.Dtos;

namespace MesoftCase.Web.Features.Products.ViewModels;

public sealed class ProductDetailViewModel
{
    public ProductDetailViewModel(
        ProductDetailDto product,
        IReadOnlyDictionary<Guid, int>? quantitiesByVariantId = null,
        Guid? preferredVariantId = null)
    {
        quantitiesByVariantId ??= new Dictionary<Guid, int>();
        Product = product;
        Variants = product.Variants
            .Select(variant => new ProductVariantSelectionViewModel(
                variant.Id,
                variant.ProductId,
                variant.Sku,
                variant.ColorName,
                variant.ColorHex,
                variant.MemoryGb,
                variant.StorageGb,
                variant.Price,
                variant.Stock,
                quantitiesByVariantId.GetValueOrDefault(variant.Id),
                variant.ImagePath,
                variant.ConfigurationKey,
                variant.ConfigurationLabel))
            .ToList();
        SelectedVariant = preferredVariantId is Guid variantId
            ? Variants.FirstOrDefault(variant => variant.Id == variantId)
            : null;
        SelectedVariant ??= Variants
            .OrderByDescending(variant => variant.AvailableToAdd > 0)
            .ThenBy(variant => variant.Price)
            .FirstOrDefault();
        Colors = product.Variants
            .GroupBy(variant => variant.ColorName, StringComparer.OrdinalIgnoreCase)
            .Select(group => new VariantColorViewModel(group.First().ColorName, group.First().ColorHex))
            .OrderBy(color => color.Name)
            .ToList();
        Configurations = product.Variants
            .GroupBy(variant => variant.ConfigurationKey)
            .Select(group =>
            {
                var first = group.First();
                return new VariantConfigurationViewModel(
                    first.ConfigurationKey,
                    first.ConfigurationLabel,
                    first.MemoryGb,
                    first.StorageGb);
            })
            .OrderBy(configuration => configuration.MemoryGb)
            .ThenBy(configuration => configuration.StorageGb)
            .ToList();
    }

    public ProductDetailDto Product { get; }

    public IReadOnlyList<ProductVariantSelectionViewModel> Variants { get; }

    public ProductVariantSelectionViewModel? SelectedVariant { get; }

    public IReadOnlyList<VariantColorViewModel> Colors { get; }

    public IReadOnlyList<VariantConfigurationViewModel> Configurations { get; }

}

public sealed record VariantColorViewModel(string Name, string Hex);

public sealed record VariantConfigurationViewModel(
    string Key,
    string Label,
    int MemoryGb,
    int StorageGb);

public sealed record ProductVariantSelectionViewModel(
    Guid Id,
    Guid ProductId,
    string Sku,
    string ColorName,
    string ColorHex,
    int MemoryGb,
    int StorageGb,
    decimal Price,
    int Stock,
    int QuantityInCart,
    string ImagePath,
    string ConfigurationKey,
    string ConfigurationLabel)
{
    public int AvailableToAdd => Math.Max(0, Math.Min(Stock - QuantityInCart, MesoftCase.Application.Cart.CartLimits.MaxQuantity - QuantityInCart));

    public bool IsInStock => Stock > 0;
}
