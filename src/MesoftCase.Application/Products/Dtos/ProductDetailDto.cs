namespace MesoftCase.Application.Products.Dtos;

public sealed record ProductDetailDto(
    Guid Id,
    string Name,
    string Slug,
    string ShortDescription,
    string Description,
    string Category,
    IReadOnlyList<ProductVariantDto> Variants)
{
    public decimal StartingPrice => Variants.Count == 0 ? 0m : Variants.Min(variant => variant.Price);

    public bool IsInStock => Variants.Any(variant => variant.IsInStock);

    public ProductVariantDto? DefaultVariant => Variants
        .OrderByDescending(variant => variant.IsInStock)
        .ThenBy(variant => variant.Price)
        .FirstOrDefault();
}
