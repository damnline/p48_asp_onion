using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace ShopApi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        // services.AddTransient<IRequestHandler<LoginCommand,string>, LoginHandler>(); 
        services.AddMediatR(cfg=>cfg.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
