using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace MesoftCase.Web.Features.Layout;

public sealed class HeaderViewComponent : ViewComponent
{
    public Task<IViewComponentResult> InvokeAsync()
    {
        var currentCulture = Thread.CurrentThread.CurrentUICulture.Name.Equals("en-US", StringComparison.OrdinalIgnoreCase)
            ? "en-US"
            : "tr-TR";

        var model = new HeaderViewModel(currentCulture, CurrentReturnUrl());
        return Task.FromResult<IViewComponentResult>(View(model));
    }

    private string CurrentReturnUrl()
    {
        var request = HttpContext.Request;
        var path = request.PathBase + request.Path;
        var query = request.Query
            .Where(parameter => !parameter.Key.Equals("culture", StringComparison.OrdinalIgnoreCase))
            .SelectMany(parameter => parameter.Value.Select(value =>
                $"{WebUtility.UrlEncode(parameter.Key)}={WebUtility.UrlEncode(value)}"));
        var queryString = string.Join("&", query);

        return string.IsNullOrWhiteSpace(queryString)
            ? path
            : $"{path}?{queryString}";
    }
}

public sealed record HeaderViewModel(string CurrentCulture, string ReturnUrl)
{
    public bool IsTurkish => CurrentCulture.Equals("tr-TR", StringComparison.OrdinalIgnoreCase);

    public bool IsEnglish => CurrentCulture.Equals("en-US", StringComparison.OrdinalIgnoreCase);
}
