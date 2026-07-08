namespace MesoftCase.Application.Cart.Dtos;

public sealed record CartWarningDto(string ResourceKey, IReadOnlyList<object> Args)
{
    public static CartWarningDto Create(string resourceKey, params object[] args)
    {
        return new CartWarningDto(resourceKey, args);
    }
}
