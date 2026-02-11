using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace ApplianceStore.Models.Dto
{
    public class Client
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public decimal Discount { get; set; }
    }
}
