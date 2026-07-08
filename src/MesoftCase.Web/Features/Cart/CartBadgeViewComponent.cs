using MesoftCase.Application.Cart.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace MesoftCase.Web.Features.Cart;

public sealed class CartBadgeViewComponent : ViewComponent
{
    private readonly ICartService _cartService;

    public CartBadgeViewComponent(ICartService cartService)
    {
        _cartService = cartService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var result = await _cartService.GetCartAsync(HttpContext.RequestAborted);
        var count = result.IsSuccess ? result.Data.TotalUnits : 0;

        return View(count);
    }
}
