using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SalesApi.Domain.Ports;
using SalesApi.Infrastructure.Http;
using SalesApi.Infrastructure.Messaging;
using SalesApi.Infrastructure.Persistence;

namespace SalesApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<VehicleApiSettings>(config.GetSection("VehicleApi"));
        services.Configure<RabbitMqSettings>(config.GetSection("RabbitMq"));

        services.AddDbContext<SalesDbContext>(options =>
            options.UseNpgsql(config.GetConnectionString("Postgres")));

        services.AddScoped<ISaleRepository, EfSaleRepository>();

        var vehicleApiBaseUrl = config.GetSection("VehicleApi")["BaseUrl"] ?? "http://localhost:5002";
        var timeout = int.TryParse(config.GetSection("VehicleApi")["TimeoutSeconds"], out var t) ? t : 5;
        services.AddHttpClient<IVehicleService, HttpVehicleService>(client =>
        {
            client.BaseAddress = new Uri(vehicleApiBaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(timeout);
        });

        services.AddSingleton<RabbitMqConnection>();
        services.AddSingleton<IDomainEventPublisher, RabbitMqEventPublisher>();

        return services;
    }

    public static async Task EnsureDatabaseCreatedAsync(this IServiceProvider provider, CancellationToken ct = default)
    {
        await using var scope = provider.CreateAsyncScope();
        var ctx = scope.ServiceProvider.GetRequiredService<SalesDbContext>();
        await ctx.Database.EnsureCreatedAsync(ct);
    }
}
