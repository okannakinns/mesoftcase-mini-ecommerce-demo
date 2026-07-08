using MesoftCase.Application.Cart.Contracts;
using MesoftCase.Application.Cart.Dtos;
using MesoftCase.Application.Common.Messages;
using MesoftCase.Application.Products.Contracts;
using MesoftCase.Web.Features.Cart.Requests;
using MesoftCase.Web.Features.Cart.ViewModels;
using MesoftCase.Web.Localization;
using Microsoft.AspNetCore.Mvc;

namespace MesoftCase.Web.Features.Cart;

[Route("cart")]
public sealed class CartController : Controller
{
    private readonly ICartService _cartService;
    private readonly IAppLocalizer _localizer;
    private readonly IProductService _productService;

    public CartController(ICartService cartService, IAppLocalizer localizer, IProductService productService)
    {
        _cartService = cartService;
        _localizer = localizer;
        _productService = productService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await _cartService.GetCartAsync(cancellationToken);
        if (result.IsFailure)
        {
            TempData["ErrorMessage"] = _localizer.Get(result.Error);
            return View(new CartViewModel(CartDto.Empty()));
        }

        return View(new CartViewModel(result.Data));
    }

    [HttpPost("items")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(AddToCartRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = _localizer.Get(MessageType.ProductAddInvalid);
            return RedirectAfterAddFailure(request.ProductId);
        }

        var result = await _cartService.AddAsync(
            new AddToCartCommand(request.ProductId, request.VariantId, request.Quantity),
            cancellationToken);

        if (result.IsFailure)
        {
            TempData["ErrorMessage"] = _localizer.Get(result.Error);
            return RedirectAfterAddFailure(request.ProductId);
        }

        TempData["CartAddedMessage"] = _localizer.Get(MessageType.CartAdded);
        var productResult = await _productService.GetProductDetailsAsync(request.ProductId, cancellationToken);
        return productResult.IsSuccess
            ? RedirectToAction("Details", "Products", new { slug = productResult.Data.Slug, variantId = request.VariantId })
            : RedirectToAction("DetailsById", "Products", new { id = request.ProductId, variantId = request.VariantId });
    }

    [HttpPost("items/{variantId:guid}/quantity")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(
        Guid variantId,
        UpdateQuantityRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = _localizer.Get(MessageType.CartQuantityUpdateInvalid);
            return RedirectToAction(nameof(Index));
        }

        var result = await _cartService.UpdateQuantityAsync(
            new UpdateCartQuantityCommand(variantId, request.Quantity),
            cancellationToken);

        TempData[result.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            result.IsSuccess ? _localizer.Get(MessageType.CartQuantityUpdated) : _localizer.Get(result.Error);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("items/{variantId:guid}/remove")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(Guid variantId, CancellationToken cancellationToken)
    {
        var result = await _cartService.RemoveAsync(variantId, cancellationToken);
        TempData[result.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            result.IsSuccess ? _localizer.Get(MessageType.CartItemRemoved) : _localizer.Get(result.Error);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("clear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Clear(CancellationToken cancellationToken)
    {
        var result = await _cartService.ClearAsync(cancellationToken);
        TempData[result.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            result.IsSuccess ? _localizer.Get(MessageType.CartCleared) : _localizer.Get(result.Error);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("purchase")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Purchase(CancellationToken cancellationToken)
    {
        var result = await _cartService.PurchaseAsync(cancellationToken);
        TempData[result.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            result.IsSuccess
                ? _localizer.Get(MessageType.PurchaseSucceeded)
                : _localizer.Get(result.Error);

        return RedirectToAction(nameof(Index));
    }

    private IActionResult RedirectAfterAddFailure(Guid productId)
    {
        return productId == Guid.Empty
            ? RedirectToAction("Index", "Products")
            : RedirectToAction("DetailsById", "Products", new { id = productId });
    }

}
