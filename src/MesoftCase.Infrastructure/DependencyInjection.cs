using MesoftCase.Application.Cart.Contracts;
using MesoftCase.Application.Products.Contracts;
using MesoftCase.Infrastructure.Cart;
using MesoftCase.Infrastructure.Products;
using Microsoft.Extensions.DependencyInjection;

namespace MesoftCase.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddSingleton<IProductRepository, JsonProductRepository>();
        services.AddScoped<ICartStore, SessionCartStore>();

        return services;
    }
}
