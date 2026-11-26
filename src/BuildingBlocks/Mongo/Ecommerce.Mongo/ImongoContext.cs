

using MongoDB.Driver;

namespace Ecommerce.Mongo;

public interface IMongoContext
{
    IMongoClient Client { get; }
    IMongoDatabase Database { get; }

    IMongoCollection<T> GetCollection<T>(string name);
}
