
using MongoDB.Driver;

namespace Ecommerce.Mongo;

public sealed class MongoContext : IMongoContext
{
    public IMongoClient Client { get; }

    public IMongoDatabase Database { get; }

    public MongoContext(
        string connectionString,
        string databaseName)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException(
                "MongoDB connection string cannot be empty.",
                nameof(connectionString));

        if (string.IsNullOrWhiteSpace(databaseName))
            throw new ArgumentException(
                "MongoDB database name cannot be empty.",
                nameof(databaseName));

        Client = new MongoClient(connectionString);

        Database = Client.GetDatabase(databaseName);
        var mongoUrl = new MongoUrl(connectionString);

        Console.WriteLine("========== MONGO DIAGNOSTICS ==========");
        Console.WriteLine($"Database: {databaseName}");
        Console.WriteLine($"Server: {mongoUrl.Server}");
        Console.WriteLine($"ReplicaSet: {mongoUrl.ReplicaSetName}");
        Console.WriteLine($"DirectConnection: {mongoUrl.DirectConnection}");
        Console.WriteLine($"TLS: {mongoUrl.UseTls}");
        Console.WriteLine("=======================================");
    }

    public IMongoCollection<T> GetCollection<T>(string name)
        => Database.GetCollection<T>(name);
}
