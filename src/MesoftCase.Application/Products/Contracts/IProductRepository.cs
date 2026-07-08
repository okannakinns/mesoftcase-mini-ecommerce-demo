using MesoftCase.Domain.Products;

namespace MesoftCase.Application.Products.Contracts;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> TryDecreaseStockAsync(
        IReadOnlyDictionary<Guid, int> quantitiesByVariantId,
        CancellationToken cancellationToken = default);
}
