namespace MesoftCase.Application.Common.Messages;

public enum MessageType
{
    None = 0,
    CartInvalidProduct,
    CartInvalidVariant,
    CartVariantMismatch,
    CartItemNotFound,
    CartOutOfStock,
    CartEmpty,
    CartStockChanged,
    CartInvalidQuantity,
    CartInsufficientStock,
    ProductsDataUnavailable,
    ProductsNotFound,
    ProductAddInvalid,
    CartQuantityUpdateInvalid,
    CartAdded,
    CartQuantityUpdated,
    CartItemRemoved,
    CartCleared,
    PurchaseSucceeded,
    ErrorPageNotFound,
    ErrorPageBadRequest,
    ErrorPageUnexpected,
    ErrorPageRequestPath,
    JsStockUnavailable,
    JsStockWithCart,
    JsStockSimple
}
