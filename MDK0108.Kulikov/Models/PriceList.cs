using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MDK0108.Kulikov.Models
{
    public class PriceList
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

        [BsonElement("type")]
        public string Type { get; set; } = string.Empty;

        [BsonElement("pricePerSquareMeter")]
        public decimal PricePerSquareMeter { get; set; }

        [BsonElement("utilityCostPerPerson")]
        public decimal UtilityCostPerPerson { get; set; }
    }
}