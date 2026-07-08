using System.Diagnostics;
using MesoftCase.Application.Common.Messages;
using MesoftCase.Web.Localization;
using MesoftCase.Web.Models;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MesoftCase.Web.Features.Common;

public sealed class ErrorController : Controller
{
    private readonly IAppLocalizer _localizer;
    private readonly ILogger<ErrorController> _logger;

    public ErrorController(IAppLocalizer localizer, ILogger<ErrorController> logger)
    {
        _localizer = localizer;
        _logger = logger;
    }

    [Route("error")]
    [Route("error/{statusCode:int}")]
    public IActionResult Index(int? statusCode = null)
    {
        var reExecuteFeature = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
        var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        var effectiveStatusCode = ResolveStatusCode(statusCode);

        Response.StatusCode = effectiveStatusCode;
        LogException(exceptionFeature, effectiveStatusCode);

        var message = _localizer.Get(ResolveMessageType(effectiveStatusCode));
        var model = new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            StatusCode = effectiveStatusCode,
            Message = reExecuteFeature is null
                ? message
                : _localizer.Get(MessageType.ErrorPageRequestPath, message, reExecuteFeature.OriginalPath)
        };

        return View("~/Views/Shared/Error.cshtml", model);
    }

    private static int ResolveStatusCode(int? statusCode)
    {
        return statusCode is >= 400 and <= 599
            ? statusCode.Value
            : StatusCodes.Status500InternalServerError;
    }

    private static MessageType ResolveMessageType(int statusCode)
    {
        return statusCode switch
        {
            StatusCodes.Status404NotFound => MessageType.ErrorPageNotFound,
            StatusCodes.Status400BadRequest => MessageType.ErrorPageBadRequest,
            _ => MessageType.ErrorPageUnexpected
        };
    }

    private void LogException(IExceptionHandlerPathFeature? exceptionFeature, int statusCode)
    {
        if (exceptionFeature?.Error is null)
        {
            return;
        }

        _logger.LogError(
            exceptionFeature.Error,
            "Unhandled exception rendered by error page. StatusCode: {StatusCode}, Path: {Path}",
            statusCode,
            exceptionFeature.Path);
    }
}
