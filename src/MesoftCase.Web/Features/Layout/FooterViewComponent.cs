using Microsoft.AspNetCore.Mvc;

namespace MesoftCase.Web.Features.Layout;

public sealed class FooterViewComponent : ViewComponent
{
    public Task<IViewComponentResult> InvokeAsync()
    {
        return Task.FromResult<IViewComponentResult>(View());
    }
}
