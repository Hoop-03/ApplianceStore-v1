using MongoDB.Bson.Serialization;
using ApplianceStore.Models;
using ApplianceStore.Models.Dto;

public static class MongoDbMappings
{
    public static void Register()
    {
        if (!BsonClassMap.IsClassMapRegistered(typeof(Appliance)))
        {
            BsonClassMap.RegisterClassMap<Appliance>(cm =>
            {
                cm.AutoMap();
                cm.SetIgnoreExtraElements(true);
            });
        }

        if (!BsonClassMap.IsClassMapRegistered(typeof(Client)))
        {
            BsonClassMap.RegisterClassMap<Client>(cm =>
            {
                cm.AutoMap();
                cm.SetIgnoreExtraElements(true);
            });
        }
    }
}