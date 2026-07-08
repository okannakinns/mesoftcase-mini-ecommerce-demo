using System.Globalization;
using MesoftCase.Application.Common.Messages;

namespace MesoftCase.Web.Localization;

public static class MessageTypeExtensions
{
    private const string DefaultCulture = "tr-TR";

    private static readonly IReadOnlyDictionary<string, IReadOnlyDictionary<MessageType, string>> Messages =
        new Dictionary<string, IReadOnlyDictionary<MessageType, string>>(StringComparer.OrdinalIgnoreCase)
        {
            ["tr-TR"] = new Dictionary<MessageType, string>
            {
                [MessageType.CartInvalidProduct] = "Ürün bulunamadı.",
                [MessageType.CartInvalidVariant] = "Seçilen ürün konfigürasyonu bulunamadı.",
                [MessageType.CartVariantMismatch] = "Seçilen konfigürasyon bu ürüne ait değil.",
                [MessageType.CartItemNotFound] = "Sepette güncellenecek ürün bulunamadı.",
                [MessageType.CartOutOfStock] = "Bu konfigürasyon şu anda stokta yok.",
                [MessageType.CartEmpty] = "Sepetiniz boş olduğu için satın alma tamamlanamadı.",
                [MessageType.CartStockChanged] = "Stok bilgisi satın alma sırasında değişti. Lütfen sepetinizi kontrol edip tekrar deneyin.",
                [MessageType.CartInvalidQuantity] = "Adet en az 1, en fazla {0} olabilir.",
                [MessageType.CartInsufficientStock] = "Yeterli stok yok. Bu konfigürasyon için kullanılabilir stok: {0}.",
                [MessageType.ProductsDataUnavailable] = "Ürünler şu anda yüklenemedi. Lütfen biraz sonra tekrar deneyin.",
                [MessageType.ProductsNotFound] = "Ürün bulunamadı.",
                [MessageType.ProductAddInvalid] = "Ürün sepete eklenemedi. Lütfen konfigürasyon ve adedi kontrol edin.",
                [MessageType.CartQuantityUpdateInvalid] = "Adet güncellenemedi. Lütfen 1 ile 10 arasında bir adet girin.",
                [MessageType.CartAdded] = "Ürün sepete eklendi.",
                [MessageType.CartQuantityUpdated] = "Sepet adedi güncellendi.",
                [MessageType.CartItemRemoved] = "Ürün sepetten kaldırıldı.",
                [MessageType.CartCleared] = "Sepet temizlendi.",
                [MessageType.PurchaseSucceeded] = "Satın alma başarılı. Stok güncellendi ve sepetiniz temizlendi.",
                [MessageType.ErrorPageNotFound] = "Aradığınız sayfa bulunamadı.",
                [MessageType.ErrorPageBadRequest] = "İstek geçerli değil.",
                [MessageType.ErrorPageUnexpected] = "Beklenmeyen bir sorun oluştu. Lütfen biraz sonra tekrar deneyin.",
                [MessageType.ErrorPageRequestPath] = "{0} İstek yolu: {1}",
                [MessageType.JsStockUnavailable] = "Stok bilgisi alınamadı.",
                [MessageType.JsStockWithCart] = "Stok: {0} adet · Sepette: {1} · Eklenebilir: {2}",
                [MessageType.JsStockSimple] = "Stok: {0} adet"
            },
            ["en-US"] = new Dictionary<MessageType, string>
            {
                [MessageType.CartInvalidProduct] = "Product could not be found.",
                [MessageType.CartInvalidVariant] = "The selected product configuration could not be found.",
                [MessageType.CartVariantMismatch] = "The selected configuration does not belong to this product.",
                [MessageType.CartItemNotFound] = "The cart item to update could not be found.",
                [MessageType.CartOutOfStock] = "This configuration is currently out of stock.",
                [MessageType.CartEmpty] = "Purchase could not be completed because your cart is empty.",
                [MessageType.CartStockChanged] = "Stock changed during purchase. Please review your cart and try again.",
                [MessageType.CartInvalidQuantity] = "Quantity must be at least 1 and at most {0}.",
                [MessageType.CartInsufficientStock] = "Insufficient stock. Available stock for this configuration: {0}.",
                [MessageType.ProductsDataUnavailable] = "Products could not be loaded right now. Please try again shortly.",
                [MessageType.ProductsNotFound] = "Product could not be found.",
                [MessageType.ProductAddInvalid] = "The product could not be added to the cart. Please check the configuration and quantity.",
                [MessageType.CartQuantityUpdateInvalid] = "Quantity could not be updated. Please enter a quantity between 1 and 10.",
                [MessageType.CartAdded] = "Product added to cart.",
                [MessageType.CartQuantityUpdated] = "Cart quantity updated.",
                [MessageType.CartItemRemoved] = "Product removed from cart.",
                [MessageType.CartCleared] = "Cart cleared.",
                [MessageType.PurchaseSucceeded] = "Purchase completed. Stock was updated and your cart was cleared.",
                [MessageType.ErrorPageNotFound] = "The page you are looking for could not be found.",
                [MessageType.ErrorPageBadRequest] = "The request is not valid.",
                [MessageType.ErrorPageUnexpected] = "An unexpected problem occurred. Please try again shortly.",
                [MessageType.ErrorPageRequestPath] = "{0} Request path: {1}",
                [MessageType.JsStockUnavailable] = "Stock information could not be loaded.",
                [MessageType.JsStockWithCart] = "Stock: {0} · In cart: {1} · Available to add: {2}",
                [MessageType.JsStockSimple] = "Stock: {0}"
            }
        };

    public static string GetLanguage(this MessageType type, CultureInfo culture, params object[] args)
    {
        if (type == MessageType.None)
        {
            return string.Empty;
        }

        var cultureName = ResolveCultureName(culture);
        var template = Messages.TryGetValue(cultureName, out var cultureMessages) &&
            cultureMessages.TryGetValue(type, out var localizedTemplate)
                ? localizedTemplate
                : Messages[DefaultCulture][type];

        return args.Length == 0
            ? template
            : string.Format(culture, template, args);
    }

    private static string ResolveCultureName(CultureInfo culture)
    {
        if (Messages.ContainsKey(culture.Name))
        {
            return culture.Name;
        }

        return culture.TwoLetterISOLanguageName.Equals("en", StringComparison.OrdinalIgnoreCase)
            ? "en-US"
            : DefaultCulture;
    }
}
