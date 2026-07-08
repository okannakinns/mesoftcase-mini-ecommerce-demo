using MesoftCase.Application.Common.Results;
using MesoftCase.Application.Products.Dtos;

namespace MesoftCase.Application.Products.Contracts;

public interface IProductService
{
    Task<Result<IReadOnlyList<ProductSummaryDto>>> GetProductsAsync(CancellationToken cancellationToken = default);

    Task<Result<ProductSearchResultDto>> SearchProductsAsync(
        ProductSearchQuery query,
        CancellationToken cancellationToken = default);

    Task<Result<ProductDetailDto>> GetProductDetailsAsync(Guid productId, CancellationToken cancellationToken = default);

    Task<Result<ProductDetailDto>> GetProductDetailsBySlugAsync(string slug, CancellationToken cancellationToken = default);
}
