namespace MesoftCase.Domain.Products;

public sealed class Product
{
    private readonly IReadOnlyList<ProductVariant> _variants;

    public Product(
        Guid id,
        string name,
        string slug,
        string shortDescription,
        string description,
        string category,
        IEnumerable<ProductVariant> variants)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Product id cannot be empty.", nameof(id));
        }

        var variantList = variants?.ToList() ?? throw new ArgumentNullException(nameof(variants));

        if (variantList.Any(variant => variant.ProductId != id))
        {
            throw new ArgumentException("All variants must belong to the product.", nameof(variants));
        }

        var duplicateSku = variantList
            .GroupBy(variant => variant.Sku, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(group => group.Count() > 1);

        if (duplicateSku is not null)
        {
            throw new ArgumentException($"Duplicate variant SKU '{duplicateSku.Key}' was found.", nameof(variants));
        }

        Id = id;
        Name = RequireText(name, nameof(name));
        Slug = RequireText(slug, nameof(slug));
        ShortDescription = RequireText(shortDescription, nameof(shortDescription));
        Description = RequireText(description, nameof(description));
        Category = RequireText(category, nameof(category));
        _variants = variantList.AsReadOnly();
    }

    public Guid Id { get; }

    public string Name { get; }

    public string Slug { get; }

    public string ShortDescription { get; }

    public string Description { get; }

    public string Category { get; }

    public IReadOnlyCollection<ProductVariant> Variants => _variants;

    public decimal StartingPrice => _variants.Count == 0 ? 0m : _variants.Min(variant => variant.Price);

    public bool IsInStock => _variants.Any(variant => variant.IsInStock);

    private static string RequireText(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value cannot be empty.", parameterName);
        }

        return value.Trim();
    }
}
