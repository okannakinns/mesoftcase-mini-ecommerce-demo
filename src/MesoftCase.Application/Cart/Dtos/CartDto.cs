namespace MesoftCase.Application.Cart.Dtos;

public sealed record CartDto(
    IReadOnlyList<CartItemDto> Items,
    int TotalUnits,
    decimal Subtotal,
    decimal GrandTotal,
    IReadOnlyList<CartWarningDto> Warnings)
{
    public bool IsEmpty => Items.Count == 0;

    public static CartDto Empty(IReadOnlyList<CartWarningDto>? warnings = null)
    {
        return new CartDto(Array.Empty<CartItemDto>(), 0, 0m, 0m, warnings ?? Array.Empty<CartWarningDto>());
    }
}
