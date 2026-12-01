using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using ShopApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using ShopApi.Application.Interfaces;
using ShopApi.Infrastructure.Security;

namespace ShopApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<DataContext>(opt=>
            opt.UseSqlite(configuration.GetConnectionString("SQLiteConnection")));

        services.AddScoped<IAppDbContext>(sp=> sp.GetRequiredService<DataContext>());
        services.AddScoped<IJwtProvider, JwtProvider>();

        services.AddSingleton<IRandomService, RandomService>();
        services.AddSingleton<IHashService, Md5HashService>();
        services.AddSingleton<IKdfService, HashKdfService>();

        return services;
    }
}
