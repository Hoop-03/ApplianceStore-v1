using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace ApplianceStore.Models.Dto
{
    public class Appliance
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; }

        public string Model { get; set; } = string.Empty;

        public int Year { get; set; }

        public decimal BasePrice { get; set; }
    }
}
