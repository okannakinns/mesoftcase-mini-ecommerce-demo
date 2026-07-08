namespace MesoftCase.Application.Products.Dtos;

public sealed record ProductVariantDto(
    Guid Id,
    Guid ProductId,
    string Sku,
    string ColorName,
    string ColorHex,
    int MemoryGb,
    int StorageGb,
    decimal Price,
    int Stock,
    string ImagePath)
{
    public bool IsInStock => Stock > 0;

    public string ConfigurationKey => $"{MemoryGb}-{StorageGb}";

    public string ConfigurationLabel => $"{MemoryGb} GB / {FormatStorage(StorageGb)}";

    private static string FormatStorage(int storageGb)
    {
        return storageGb >= 1024 && storageGb % 1024 == 0
            ? $"{storageGb / 1024} TB"
            : $"{storageGb} GB";
    }
}
