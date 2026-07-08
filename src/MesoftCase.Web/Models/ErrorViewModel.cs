namespace MesoftCase.Web.Models;

public sealed class ErrorViewModel
{
    public string? RequestId { get; set; }

    public int StatusCode { get; set; }

    public string Message { get; set; } = string.Empty;

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
