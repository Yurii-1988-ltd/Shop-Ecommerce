
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Ecommerce.Infrastructure.Messaging;

public static class MassTransitExtensions
{
    public static IServiceCollection AddCustomTransit(
        this IServiceCollection services,
        IConfiguration configuration,
        params Assembly[] assemblies)
    {
        var connectionString = configuration
            .GetConnectionString("messaging")
            ?? throw new InvalidOperationException(
                "Connection string 'messaging' for RabbitMQ is missing.");

        services.AddMassTransit(x =>
        {
            // Register consumers from module assemblies.
            x.AddConsumers(assemblies);

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(connectionString);

                // Retry failed messages.
                cfg.UseMessageRetry(retry =>
                {
                    retry.Exponential(
                        retryLimit: 3,
                        minInterval: TimeSpan.FromSeconds(2),
                        maxInterval: TimeSpan.FromSeconds(30),
                        intervalDelta: TimeSpan.FromSeconds(5));
                });

                // Automatically configure receive endpoints.
                cfg.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}
