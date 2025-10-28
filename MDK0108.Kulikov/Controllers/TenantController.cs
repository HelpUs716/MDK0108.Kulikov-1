using Microsoft.AspNetCore.Mvc;
using MDK0108.Kulikov.Data;
using MDK0108.Kulikov.Models;
using MDK0108.Kulikov.Services;
using MongoDB.Driver;
using System.Threading.Tasks;

namespace MDK0108.Kulikov.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TenantController : ControllerBase
    {
        private readonly MongoDbContext _context;
        private readonly CalculationService _calcService;

        public TenantController(MongoDbContext context, CalculationService calcService)
        {
            _context = context;
            _calcService = calcService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Tenant>>> GetAll()
        {
            var tenants = await _context.Tenants.Find(_ => true).ToListAsync();
            return Ok(tenants);
        }

        [HttpPost]
        public async Task<ActionResult> Create(Tenant tenant)
        {
            await _calcService.CalculateTenantCostsAsync(tenant);
            await _context.Tenants.InsertOneAsync(tenant);
            return CreatedAtAction(nameof(GetAll), new { id = tenant.Id }, tenant);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, Tenant updatedTenant)
        {
            var existing = await _context.Tenants.Find(t => t.Id == id).FirstOrDefaultAsync();
            if (existing == null)
                return NotFound();

            existing.FullName = updatedTenant.FullName;
            existing.ResidentsCount = updatedTenant.ResidentsCount;
            existing.Area = updatedTenant.Area;
            existing.ApartmentType = updatedTenant.ApartmentType;
            existing.PaidAmount = updatedTenant.PaidAmount;

            await _calcService.CalculateTenantCostsAsync(existing);
            await _context.Tenants.ReplaceOneAsync(t => t.Id == id, existing);
            return Ok(existing);
        }
    }
}