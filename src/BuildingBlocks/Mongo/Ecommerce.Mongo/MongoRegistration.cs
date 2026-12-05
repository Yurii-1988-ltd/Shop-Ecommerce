using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Ecommerce.Mongo;

public static class MongoRegistration
{
    public static IServiceCollection AddMongo(
        this IServiceCollection services,
        IConfiguration configuration,
        string connectionName,
        string databaseName)
    {
        var connectionString = configuration.GetConnectionString(connectionName)
            ?? throw new InvalidOperationException(
                $"ConnectionStrings:{connectionName} not found.");

        services.AddKeyedSingleton<IMongoContext>(
            connectionName,
            (_, _) => new MongoContext(connectionString, databaseName));

        return services;
    }
}