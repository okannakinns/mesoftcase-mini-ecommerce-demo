namespace MesoftCase.Application.Cart.Dtos;

public sealed record UpdateCartQuantityCommand(Guid VariantId, int Quantity);
