using MesoftCase.Application.Common.Messages;
using MesoftCase.Application.Common.Results;

namespace MesoftCase.Application.Products;

public static class ProductErrors
{
    public static readonly Error DataUnavailable = new(
        "Products.DataUnavailable",
        MessageType.ProductsDataUnavailable);

    public static readonly Error NotFound = new(
        "Products.NotFound",
        MessageType.ProductsNotFound);
}
