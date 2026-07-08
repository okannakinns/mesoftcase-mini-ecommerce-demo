using MesoftCase.Application.Cart.Dtos;
using MesoftCase.Application.Common.Results;

namespace MesoftCase.Application.Cart.Contracts;

public interface ICartService
{
    Task<Result<CartDto>> GetCartAsync(CancellationToken cancellationToken = default);

    Task<Result<CartDto>> AddAsync(AddToCartCommand command, CancellationToken cancellationToken = default);

    Task<Result<CartDto>> UpdateQuantityAsync(UpdateCartQuantityCommand command, CancellationToken cancellationToken = default);

    Task<Result<CartDto>> RemoveAsync(Guid variantId, CancellationToken cancellationToken = default);

    Task<Result<CartDto>> ClearAsync(CancellationToken cancellationToken = default);

    Task<Result<CartDto>> PurchaseAsync(CancellationToken cancellationToken = default);
}
