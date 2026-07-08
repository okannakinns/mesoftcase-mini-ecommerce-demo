using MesoftCase.Application.Common.Messages;
using MesoftCase.Application.Common.Results;

namespace MesoftCase.Application.Cart;

public static class CartErrors
{
    public static readonly Error InvalidProduct = new(
        "Cart.InvalidProduct",
        MessageType.CartInvalidProduct);

    public static readonly Error InvalidVariant = new(
        "Cart.InvalidVariant",
        MessageType.CartInvalidVariant);

    public static readonly Error VariantMismatch = new(
        "Cart.VariantMismatch",
        MessageType.CartVariantMismatch);

    public static readonly Error ItemNotFound = new(
        "Cart.ItemNotFound",
        MessageType.CartItemNotFound);

    public static readonly Error OutOfStock = new(
        "Cart.OutOfStock",
        MessageType.CartOutOfStock);

    public static readonly Error EmptyCart = new(
        "Cart.EmptyCart",
        MessageType.CartEmpty);

    public static readonly Error StockChanged = new(
        "Cart.StockChanged",
        MessageType.CartStockChanged);

    public static Error InvalidQuantity(int maxQuantity)
    {
        return new Error(
            "Cart.InvalidQuantity",
            MessageType.CartInvalidQuantity,
            maxQuantity);
    }

    public static Error InsufficientStock(int availableStock)
    {
        return new Error(
            "Cart.InsufficientStock",
            MessageType.CartInsufficientStock,
            availableStock);
    }
}
