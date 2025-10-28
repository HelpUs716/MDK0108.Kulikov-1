using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MDK0108.Kulikov.Models
{
    public class Tenant
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

        [BsonElement("fullName")]
        public string FullName { get; set; } = string.Empty;

        [BsonElement("residentsCount")]
        public int ResidentsCount { get; set; }

        [BsonElement("area")]
        public decimal Area { get; set; }

        [BsonElement("apartmentType")]
        public string ApartmentType { get; set; } = string.Empty;

        [BsonElement("totalApartmentCost")]
        public decimal TotalApartmentCost { get; set; }

        [BsonElement("monthlyUtilityBill")]
        public decimal MonthlyUtilityBill { get; set; }

        [BsonElement("paidAmount")]
        public decimal PaidAmount { get; set; }

        [BsonElement("debt")]
        public decimal Debt => MonthlyUtilityBill - PaidAmount;
    }
}