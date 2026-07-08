using MesoftCase.Domain.Cart;

namespace MesoftCase.Application.Cart.Contracts;

public interface ICartStore
{
    Task<IReadOnlyList<CartItem>> GetItemsAsync(CancellationToken cancellationToken = default);

    Task SaveItemsAsync(IReadOnlyList<CartItem> items, CancellationToken cancellationToken = default);

    Task ClearAsync(CancellationToken cancellationToken = default);
}
