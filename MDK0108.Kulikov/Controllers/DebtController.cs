using Microsoft.AspNetCore.Mvc;
using MDK0108.Kulikov.Data;
using MDK0108.Kulikov.Models;
using MongoDB.Driver;
using System.Linq;
using System.Threading.Tasks;

namespace MDK0108.Kulikov.Controllers
{
    [ApiController]
    [Route("api/debts")]
    public class DebtController : ControllerBase
    {
        private readonly MongoDbContext _context;

        public DebtController(MongoDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<DebtReport>>> GetDebtors()
        {
            var tenants = await _context.Tenants
                .Find(t => t.Debt > 0)
                .ToListAsync();

            var report = tenants.Select(t => new DebtReport
            {
                FullName = t.FullName,
                Debt = t.Debt
            }).ToList();

            return Ok(report);
        }
    }
}