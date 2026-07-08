using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace MesoftCase.Web.Features.Common;

[Route("culture")]
public sealed class CultureController : Controller
{
    private static readonly HashSet<string> SupportedCultures = new(StringComparer.OrdinalIgnoreCase)
    {
        "tr-TR",
        "en-US"
    };

    [HttpGet("set")]
    public IActionResult Set(string culture, string? returnUrl = null)
    {
        var safeCulture = SupportedCultures.Contains(culture) ? culture : "tr-TR";

        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(safeCulture)),
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                HttpOnly = false,
                IsEssential = true,
                SameSite = SameSiteMode.Lax
            });

        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl : "/products");
    }
}
