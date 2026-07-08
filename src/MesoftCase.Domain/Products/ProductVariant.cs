namespace MesoftCase.Domain.Products;

public sealed class ProductVariant
{
    public ProductVariant(
        Guid id,
        Guid productId,
        string sku,
        string colorName,
        string colorHex,
        int memoryGb,
        int storageGb,
        decimal price,
        int stock,
        string imagePath)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Variant id cannot be empty.", nameof(id));
        }

        if (productId == Guid.Empty)
        {
            throw new ArgumentException("Product id cannot be empty.", nameof(productId));
        }

        if (memoryGb <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(memoryGb), "Memory must be greater than zero.");
        }

        if (storageGb <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(storageGb), "Storage must be greater than zero.");
        }

        if (price <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Price must be greater than zero.");
        }

        if (stock < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stock), "Stock cannot be negative.");
        }

        Id = id;
        ProductId = productId;
        Sku = RequireText(sku, nameof(sku));
        ColorName = RequireText(colorName, nameof(colorName));
        ColorHex = RequireText(colorHex, nameof(colorHex));
        MemoryGb = memoryGb;
        StorageGb = storageGb;
        Price = price;
        Stock = stock;
        ImagePath = RequireText(imagePath, nameof(imagePath));
    }

    public Guid Id { get; }

    public Guid ProductId { get; }

    public string Sku { get; }

    public string ColorName { get; }

    public string ColorHex { get; }

    public int MemoryGb { get; }

    public int StorageGb { get; }

    public decimal Price { get; }

    public int Stock { get; }

    public string ImagePath { get; }

    public bool IsInStock => Stock > 0;

    public string ConfigurationLabel => $"{MemoryGb} GB / {FormatStorage(StorageGb)}";

    private static string RequireText(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value cannot be empty.", parameterName);
        }

        return value.Trim();
    }

    private static string FormatStorage(int storageGb)
    {
        return storageGb >= 1024 && storageGb % 1024 == 0
            ? $"{storageGb / 1024} TB"
            : $"{storageGb} GB";
    }
}
