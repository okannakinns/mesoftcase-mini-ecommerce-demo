namespace MesoftCase.Application.Cart.Dtos;

public sealed record CartItemDto(
    Guid ProductId,
    Guid VariantId,
    string ProductName,
    string Sku,
    string ColorName,
    string ColorHex,
    int MemoryGb,
    int StorageGb,
    decimal UnitPrice,
    int Quantity,
    int Stock,
    string ImagePath)
{
    public decimal LineTotal => UnitPrice * Quantity;

    public string ConfigurationLabel => $"{MemoryGb} GB / {FormatStorage(StorageGb)}";

    public bool CanIncrease => Quantity < Stock && Quantity < CartLimits.MaxQuantity;

    public bool CanDecrease => Quantity > CartLimits.MinQuantity;

    private static string FormatStorage(int storageGb)
    {
        return storageGb >= 1024 && storageGb % 1024 == 0
            ? $"{storageGb / 1024} TB"
            : $"{storageGb} GB";
    }
}
