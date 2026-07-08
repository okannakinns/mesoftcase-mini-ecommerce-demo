using MesoftCase.Application.Cart.Contracts;
using MesoftCase.Domain.Cart;
using MesoftCase.Infrastructure.Serialization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace MesoftCase.Infrastructure.Cart;

public sealed class SessionCartStore : ICartStore
{
    public const string SessionKey = "MesoftCase.Cart";

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<SessionCartStore> _logger;

    public SessionCartStore(IHttpContextAccessor httpContextAccessor, ILogger<SessionCartStore> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public Task<IReadOnlyList<CartItem>> GetItemsAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var session = GetSession();
        if (session is null)
        {
            _logger.LogWarning("Cart session was requested outside an HTTP session context.");
            return Task.FromResult<IReadOnlyList<CartItem>>(Array.Empty<CartItem>());
        }

        try
        {
            var storedItems = session.GetJson<List<StoredCartItem>>(SessionKey) ?? [];
            var items = storedItems
                .Where(item => item.ProductId != Guid.Empty && item.VariantId != Guid.Empty && item.Quantity > 0)
                .Select(item => new CartItem(item.ProductId, item.VariantId, item.Quantity))
                .ToList();

            return Task.FromResult<IReadOnlyList<CartItem>>(items);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to read cart data from session.");
            session.Remove(SessionKey);
            return Task.FromResult<IReadOnlyList<CartItem>>(Array.Empty<CartItem>());
        }
    }

    public Task SaveItemsAsync(IReadOnlyList<CartItem> items, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var session = GetSession();
        if (session is null)
        {
            _logger.LogWarning("Cart session save was requested outside an HTTP session context.");
            return Task.CompletedTask;
        }

        try
        {
            var storedItems = items
                .Select(item => new StoredCartItem(item.ProductId, item.VariantId, item.Quantity))
                .ToList();

            session.SetJson(SessionKey, storedItems);
            return Task.CompletedTask;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to save cart data into session.");
            throw;
        }
    }

    public Task ClearAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var session = GetSession();
        if (session is null)
        {
            _logger.LogWarning("Cart session clear was requested outside an HTTP session context.");
            return Task.CompletedTask;
        }

        session.Remove(SessionKey);
        return Task.CompletedTask;
    }

    private ISession? GetSession()
    {
        return _httpContextAccessor.HttpContext?.Session;
    }

    private sealed record StoredCartItem(Guid ProductId, Guid VariantId, int Quantity);
}
