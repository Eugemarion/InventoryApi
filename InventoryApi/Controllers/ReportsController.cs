using InventoryApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryApi.Controllers
{
    [ApiController]
    [Route("api/products/reports")]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ReportsController(AppDbContext db)
        {
            _db = db;
        }

        // GET: /api/products/reports/low-stock?threshold=5
        [HttpGet("low-stock")]
        public async Task<ActionResult> LowStock([FromQuery] int threshold = 5)
        {
            if (threshold < 0) return BadRequest("threshold no puede ser negativo.");

            var items = await _db.Productos
                .Where(p => p.Stock <= threshold)
                .OrderBy(p => p.Stock)
                .Select(p => new
                {
                    p.Id,
                    p.Sku,
                    p.Nombre,
                    p.Categoria,
                    p.Stock
                })
                .ToListAsync();

            return Ok(items);
        }

        // GET: /api/products/reports/total-by-category
        [HttpGet("total-by-category")]
        public async Task<ActionResult> TotalByCategory()
        {
            var items = await _db.Productos
                .GroupBy(p => string.IsNullOrWhiteSpace(p.Categoria) ? "General" : p.Categoria)
                .Select(g => new
                {
                    Categoria = g.Key,
                    TotalStock = g.Sum(x => x.Stock)
                })
                .OrderBy(x => x.Categoria)
                .ToListAsync();

            return Ok(items);
        }

        // GET: /api/products/reports/total-value
        [HttpGet("total-value")]
        public async Task<ActionResult> TotalValue()
        {
            var total = await _db.Productos
                .SumAsync(p => p.Precio * p.Stock);

            return Ok(new { TotalValue = total });
        }
    }
}
