using MDK0108.Kulikov.Data;
using MDK0108.Kulikov.Models;
using MongoDB.Driver;
using System.Threading.Tasks;

namespace MDK0108.Kulikov.Services
{
    public class CalculationService
    {
        private readonly MongoDbContext _context;

        public CalculationService(MongoDbContext context)
        {
            _context = context;
        }

        public async Task CalculateTenantCostsAsync(Tenant tenant)
        {
            var priceList = await _context.PriceLists
                .Find(p => p.Type == tenant.ApartmentType)
                .FirstOrDefaultAsync();

            if (priceList == null)
                throw new InvalidOperationException($"Не найден прейскурант для типа квартиры '{tenant.ApartmentType}'");

            tenant.TotalApartmentCost = tenant.Area * priceList.PricePerSquareMeter;
            tenant.MonthlyUtilityBill = tenant.ResidentsCount * priceList.UtilityCostPerPerson;
        }
    }
}