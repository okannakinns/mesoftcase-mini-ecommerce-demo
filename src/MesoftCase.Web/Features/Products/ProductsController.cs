using MesoftCase.Application.Cart.Contracts;
using MesoftCase.Application.Products;
using MesoftCase.Application.Products.Contracts;
using MesoftCase.Web.Features.Products.Requests;
using MesoftCase.Web.Features.Products.ViewModels;
using MesoftCase.Web.Localization;
using Microsoft.AspNetCore.Mvc;

namespace MesoftCase.Web.Features.Products;

[Route("products")]
public sealed class ProductsController : Controller
{
    private readonly ICartService _cartService;
    private readonly IAppLocalizer _localizer;
    private readonly IProductService _productService;

    public ProductsController(
        IProductService productService,
        ICartService cartService,
        IAppLocalizer localizer)
    {
        _productService = productService;
        _cartService = cartService;
        _localizer = localizer;
    }

    [HttpGet("")]
    [HttpGet("/")]
    public async Task<IActionResult> Index([FromQuery] ProductSearchRequest request, CancellationToken cancellationToken)
    {
        var query = request.ToQuery();
        var result = await _productService.SearchProductsAsync(query, cancellationToken);
        var model = result.IsSuccess
            ? new ProductListViewModel(result.Data, null)
            : ProductListViewModel.Empty(query, _localizer.Get(result.Error));

        if (Request.Query.ContainsKey("ajax"))
        {
            return PartialView("_ProductCardsPage", model);
        }

        return View(model);
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> Details(string slug, Guid? variantId, CancellationToken cancellationToken)
    {
        var result = await _productService.GetProductDetailsBySlugAsync(slug, cancellationToken);
        if (result.IsSuccess)
        {
            var cartResult = await _cartService.GetCartAsync(cancellationToken);
            var quantitiesByVariantId = cartResult.IsSuccess
                ? cartResult.Data.Items.ToDictionary(item => item.VariantId, item => item.Quantity)
                : new Dictionary<Guid, int>();

            return View(new ProductDetailViewModel(result.Data, quantitiesByVariantId, variantId));
        }

        if (result.Error == ProductErrors.NotFound)
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
            return View("NotFound", new ProductNotFoundViewModel(Guid.Empty));
        }

        TempData["ErrorMessage"] = _localizer.Get(result.Error);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{id:guid}", Order = -1)]
    public async Task<IActionResult> DetailsById(Guid id, Guid? variantId, CancellationToken cancellationToken)
    {
        var result = await _productService.GetProductDetailsAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            if (result.Error == ProductErrors.NotFound)
            {
                Response.StatusCode = StatusCodes.Status404NotFound;
                return View("NotFound", new ProductNotFoundViewModel(id));
            }

            TempData["ErrorMessage"] = _localizer.Get(result.Error);
            return RedirectToAction(nameof(Index));
        }

        var culture = Request.Query["culture"].ToString();
        return string.IsNullOrWhiteSpace(culture)
            ? RedirectToActionPermanent(nameof(Details), new { slug = result.Data.Slug, variantId })
            : RedirectToActionPermanent(nameof(Details), new { slug = result.Data.Slug, variantId, culture });
    }
}
