namespace MesoftCase.Domain.Cart;

public sealed class CartItem
{
    public CartItem(Guid productId, Guid variantId, int quantity)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException("Product id cannot be empty.", nameof(productId));
        }

        if (variantId == Guid.Empty)
        {
            throw new ArgumentException("Variant id cannot be empty.", nameof(variantId));
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }

        ProductId = productId;
        VariantId = variantId;
        Quantity = quantity;
    }

    public Guid ProductId { get; }

    public Guid VariantId { get; }

    public int Quantity { get; }

    public CartItem WithQuantity(int quantity)
    {
        return new CartItem(ProductId, VariantId, quantity);
    }
}
