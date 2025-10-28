using Microsoft.AspNetCore.Mvc;
using MDK0108.Kulikov.Data;
using MDK0108.Kulikov.Models;
using MongoDB.Driver;
using System.Threading.Tasks;

namespace MDK0108.Kulikov.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PriceListController : ControllerBase
    {
        private readonly MongoDbContext _context;

        public PriceListController(MongoDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<PriceList>>> GetAll()
        {
            var lists = await _context.PriceLists.Find(_ => true).ToListAsync();
            return Ok(lists);
        }

        [HttpPost]
        public async Task<ActionResult> Create(PriceList priceList)
        {
            await _context.PriceLists.InsertOneAsync(priceList);
            return CreatedAtAction(nameof(GetAll), new { id = priceList.Id }, priceList);
        }
    }
}