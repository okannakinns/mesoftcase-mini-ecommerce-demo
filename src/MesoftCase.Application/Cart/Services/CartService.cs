using MesoftCase.Application.Cart.Contracts;
using MesoftCase.Application.Cart.Dtos;
using MesoftCase.Application.Common.Results;
using MesoftCase.Application.Products.Contracts;
using MesoftCase.Domain.Cart;
using MesoftCase.Domain.Products;

namespace MesoftCase.Application.Cart.Services;

public sealed class CartService : ICartService
{
    private readonly ICartStore _cartStore;
    private readonly IProductRepository _productRepository;

    public CartService(ICartStore cartStore, IProductRepository productRepository)
    {
        _cartStore = cartStore;
        _productRepository = productRepository;
    }

    public async Task<Result<CartDto>> GetCartAsync(CancellationToken cancellationToken = default)
    {
        var items = await _cartStore.GetItemsAsync(cancellationToken);
        var cart = await BuildCartAsync(items, repairStoredCart: true, cancellationToken);
        return Result<CartDto>.Success(cart);
    }

    public async Task<Result<CartDto>> AddAsync(AddToCartCommand command, CancellationToken cancellationToken = default)
    {
        var quantityValidation = ValidateQuantity(command.Quantity);
        if (quantityValidation.IsFailure)
        {
            return Result<CartDto>.Failure(quantityValidation.Error);
        }

        var product = await _productRepository.GetByIdAsync(command.ProductId, cancellationToken);
        if (product is null)
        {
            return Result<CartDto>.Failure(CartErrors.InvalidProduct);
        }

        var variant = product.Variants.FirstOrDefault(candidate => candidate.Id == command.VariantId);
        if (variant is null)
        {
            return Result<CartDto>.Failure(CartErrors.VariantMismatch);
        }

        var stockValidation = ValidateStock(variant, command.Quantity);
        if (stockValidation.IsFailure)
        {
            return Result<CartDto>.Failure(stockValidation.Error);
        }

        var items = (await _cartStore.GetItemsAsync(cancellationToken)).ToList();
        var existingItemIndex = items.FindIndex(item => item.VariantId == command.VariantId);
        var finalQuantity = command.Quantity;

        if (existingItemIndex >= 0)
        {
            finalQuantity += items[existingItemIndex].Quantity;
            var finalQuantityValidation = ValidateQuantity(finalQuantity);
            if (finalQuantityValidation.IsFailure)
            {
                return Result<CartDto>.Failure(finalQuantityValidation.Error);
            }

            var finalStockValidation = ValidateStock(variant, finalQuantity);
            if (finalStockValidation.IsFailure)
            {
                return Result<CartDto>.Failure(finalStockValidation.Error);
            }

            items[existingItemIndex] = items[existingItemIndex].WithQuantity(finalQuantity);
        }
        else
        {
            items.Add(new CartItem(product.Id, variant.Id, finalQuantity));
        }

        await _cartStore.SaveItemsAsync(items, cancellationToken);
        var cart = await BuildCartAsync(items, repairStoredCart: false, cancellationToken);
        return Result<CartDto>.Success(cart);
    }

    public async Task<Result<CartDto>> UpdateQuantityAsync(UpdateCartQuantityCommand command, CancellationToken cancellationToken = default)
    {
        var quantityValidation = ValidateQuantity(command.Quantity);
        if (quantityValidation.IsFailure)
        {
            return Result<CartDto>.Failure(quantityValidation.Error);
        }

        var resolvedVariant = await FindVariantAsync(command.VariantId, cancellationToken);
        if (resolvedVariant is null)
        {
            return Result<CartDto>.Failure(CartErrors.InvalidVariant);
        }

        var stockValidation = ValidateStock(resolvedVariant.Value.Variant, command.Quantity);
        if (stockValidation.IsFailure)
        {
            return Result<CartDto>.Failure(stockValidation.Error);
        }

        var items = (await _cartStore.GetItemsAsync(cancellationToken)).ToList();
        var existingItemIndex = items.FindIndex(item => item.VariantId == command.VariantId);
        if (existingItemIndex < 0)
        {
            return Result<CartDto>.Failure(CartErrors.ItemNotFound);
        }

        items[existingItemIndex] = new CartItem(
            resolvedVariant.Value.Product.Id,
            resolvedVariant.Value.Variant.Id,
            command.Quantity);

        await _cartStore.SaveItemsAsync(items, cancellationToken);
        var cart = await BuildCartAsync(items, repairStoredCart: false, cancellationToken);
        return Result<CartDto>.Success(cart);
    }

    public async Task<Result<CartDto>> RemoveAsync(Guid variantId, CancellationToken cancellationToken = default)
    {
        if (variantId == Guid.Empty)
        {
            return Result<CartDto>.Failure(CartErrors.InvalidVariant);
        }

        var items = (await _cartStore.GetItemsAsync(cancellationToken))
            .Where(item => item.VariantId != variantId)
            .ToList();

        await _cartStore.SaveItemsAsync(items, cancellationToken);
        var cart = await BuildCartAsync(items, repairStoredCart: false, cancellationToken);
        return Result<CartDto>.Success(cart);
    }

    public async Task<Result<CartDto>> ClearAsync(CancellationToken cancellationToken = default)
    {
        await _cartStore.ClearAsync(cancellationToken);
        return Result<CartDto>.Success(CartDto.Empty());
    }

    public async Task<Result<CartDto>> PurchaseAsync(CancellationToken cancellationToken = default)
    {
        var storedItems = await _cartStore.GetItemsAsync(cancellationToken);
        var cart = await BuildCartAsync(storedItems, repairStoredCart: true, cancellationToken);

        if (cart.IsEmpty)
        {
            return Result<CartDto>.Failure(CartErrors.EmptyCart);
        }

        var quantitiesByVariantId = cart.Items.ToDictionary(
            item => item.VariantId,
            item => item.Quantity);

        var stockUpdated = await _productRepository.TryDecreaseStockAsync(quantitiesByVariantId, cancellationToken);
        if (!stockUpdated)
        {
            return Result<CartDto>.Failure(CartErrors.StockChanged);
        }

        await _cartStore.ClearAsync(cancellationToken);
        return Result<CartDto>.Success(CartDto.Empty(cart.Warnings));
    }

    private static Result ValidateQuantity(int quantity)
    {
        return quantity is < CartLimits.MinQuantity or > CartLimits.MaxQuantity
            ? Result.Failure(CartErrors.InvalidQuantity(CartLimits.MaxQuantity))
            : Result.Success();
    }

    private static Result ValidateStock(ProductVariant variant, int quantity)
    {
        if (!variant.IsInStock)
        {
            return Result.Failure(CartErrors.OutOfStock);
        }

        return quantity > variant.Stock
            ? Result.Failure(CartErrors.InsufficientStock(variant.Stock))
            : Result.Success();
    }

    private async Task<(Product Product, ProductVariant Variant)?> FindVariantAsync(
        Guid variantId,
        CancellationToken cancellationToken)
    {
        if (variantId == Guid.Empty)
        {
            return null;
        }

        var products = await _productRepository.GetAllAsync(cancellationToken);
        foreach (var product in products)
        {
            var variant = product.Variants.FirstOrDefault(candidate => candidate.Id == variantId);
            if (variant is not null)
            {
                return (product, variant);
            }
        }

        return null;
    }

    private async Task<CartDto> BuildCartAsync(
        IReadOnlyList<CartItem> items,
        bool repairStoredCart,
        CancellationToken cancellationToken)
    {
        if (items.Count == 0)
        {
            return CartDto.Empty();
        }

        var products = await _productRepository.GetAllAsync(cancellationToken);
        var productLookup = products.ToDictionary(product => product.Id);
        var resolvedItems = new List<CartItemDto>();
        var cleanedItems = new List<CartItem>();
        var warnings = new List<CartWarningDto>();

        foreach (var item in items)
        {
            if (!productLookup.TryGetValue(item.ProductId, out var product))
            {
                warnings.Add(CartWarningDto.Create("CartWarningMissingProductRemoved"));
                continue;
            }

            var variant = product.Variants.FirstOrDefault(candidate => candidate.Id == item.VariantId);
            if (variant is null)
            {
                warnings.Add(CartWarningDto.Create("CartWarningMissingVariantRemoved", product.Name));
                continue;
            }

            if (!variant.IsInStock)
            {
                warnings.Add(CartWarningDto.Create("CartWarningOutOfStockRemoved", product.Name, variant.ConfigurationLabel));
                continue;
            }

            var maxAllowed = Math.Min(CartLimits.MaxQuantity, variant.Stock);
            var quantity = Math.Clamp(item.Quantity, CartLimits.MinQuantity, maxAllowed);
            if (quantity != item.Quantity)
            {
                warnings.Add(CartWarningDto.Create("CartWarningQuantityAdjusted", product.Name, variant.ConfigurationLabel, quantity));
            }

            cleanedItems.Add(new CartItem(product.Id, variant.Id, quantity));
            resolvedItems.Add(new CartItemDto(
                product.Id,
                variant.Id,
                product.Name,
                variant.Sku,
                variant.ColorName,
                variant.ColorHex,
                variant.MemoryGb,
                variant.StorageGb,
                variant.Price,
                quantity,
                variant.Stock,
                variant.ImagePath));
        }

        if (repairStoredCart && CartChanged(items, cleanedItems))
        {
            await _cartStore.SaveItemsAsync(cleanedItems, cancellationToken);
        }

        var subtotal = resolvedItems.Sum(item => item.LineTotal);
        return new CartDto(
            resolvedItems,
            resolvedItems.Sum(item => item.Quantity),
            subtotal,
            subtotal,
            warnings);
    }

    private static bool CartChanged(IReadOnlyList<CartItem> originalItems, IReadOnlyList<CartItem> cleanedItems)
    {
        if (originalItems.Count != cleanedItems.Count)
        {
            return true;
        }

        for (var index = 0; index < originalItems.Count; index++)
        {
            var original = originalItems[index];
            var cleaned = cleanedItems[index];
            if (original.ProductId != cleaned.ProductId ||
                original.VariantId != cleaned.VariantId ||
                original.Quantity != cleaned.Quantity)
            {
                return true;
            }
        }

        return false;
    }
}
