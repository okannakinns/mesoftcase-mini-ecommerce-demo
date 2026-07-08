namespace MesoftCase.Application.Cart.Dtos;

public sealed record AddToCartCommand(Guid ProductId, Guid VariantId, int Quantity);
