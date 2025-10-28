using MongoDB.Driver;
using MDK0108.Kulikov.Models;

namespace MDK0108.Kulikov.Data
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("MongoDb")
                                   ?? "mongodb://localhost:27017";
            var client = new MongoClient(connectionString);
            _database = client.GetDatabase("MDK0108DB");
        }

        public IMongoCollection<PriceList> PriceLists => _database.GetCollection<PriceList>("PriceLists");
        public IMongoCollection<Tenant> Tenants => _database.GetCollection<Tenant>("Tenants");
    }
}