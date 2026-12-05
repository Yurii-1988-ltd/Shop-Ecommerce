using Ecommerce.Domain.Domain;
using MongoDB.Bson.Serialization;

public static class EntityMapping
{
    private static bool _registered;

    public static void Register()
    {
        if (_registered)
            return;

        BsonClassMap.RegisterClassMap<Entity>(map =>
        {
            map.AutoMap();

            map.MapIdMember(x => x.Id);
        });

        _registered = true;
    }
}