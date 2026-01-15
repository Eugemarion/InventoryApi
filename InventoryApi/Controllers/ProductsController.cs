using InventoryApi.Data;
using InventoryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryApi.DTOs;
using InventoryApi.DTOs;
using InventoryApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;



namespace InventoryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ProductsController(AppDbContext db)
        {
            _db = db;
        }

        // GET: api/products
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<Producto>>> GetAll(
            [FromQuery] string? search,
            [FromQuery] string? category)
        {
            var query = _db.Productos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                string s = search.Trim().ToLower();
                query = query.Where(p =>
                    p.Nombre.ToLower().Contains(s) ||
                    p.Sku.ToLower().Contains(s));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                string c = category.Trim().ToLower();
                query = query.Where(p => p.Categoria.ToLower() == c);
            }

            var items = await query
                .OrderBy(p => p.Nombre)
                .ToListAsync();

            return Ok(items);
        }

        // GET: api/products/5
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<Producto>> GetById(int id)
        {
            var p = await _db.Productos.FindAsync(id);
            if (p == null) return NotFound();

            return Ok(p);
        }

        // POST: api/products
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Create(ProductoCreateDto dto)
        {
            // Con [ApiController], si el DTO no cumple DataAnnotations,
            // ASP.NET devuelve 400 automáticamente con detalles.
            string sku = dto.Sku.Trim().ToUpper();
            string nombre = dto.Nombre.Trim();
            string categoria = string.IsNullOrWhiteSpace(dto.Categoria) ? "General" : dto.Categoria.Trim();

            bool skuExiste = await _db.Productos.AnyAsync(p => p.Sku == sku);
            if (skuExiste) return Conflict("SKU duplicado.");

            var producto = new Producto
            {
                Sku = sku,
                Nombre = nombre,
                Categoria = categoria,
                Precio = dto.Precio,
                Stock = dto.Stock,
                FechaCreacion = DateTime.Now
            };

            _db.Productos.Add(producto);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = producto.Id }, producto);
        }


        // PUT: api/products/5
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Update(int id, ProductoUpdateDto dto)
        {
            var p = await _db.Productos.FindAsync(id);
            if (p == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(dto.Nombre))
                p.Nombre = dto.Nombre.Trim();

            if (!string.IsNullOrWhiteSpace(dto.Categoria))
                p.Categoria = dto.Categoria.Trim();

            if (dto.Precio.HasValue)
                p.Precio = dto.Precio.Value;

            await _db.SaveChangesAsync();
            return NoContent();
        }


        // DELETE: api/products/5
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Delete(int id)
        {
            var p = await _db.Productos.FindAsync(id);
            if (p == null) return NotFound();

            _db.Productos.Remove(p);
            await _db.SaveChangesAsync();

            return NoContent();
        }

        // PATCH: api/products/5/stock?delta=-3
        [HttpPatch("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Patch(int id, ProductoPatchDto dto)
        {
            var p = await _db.Productos.FindAsync(id);
            if (p == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(dto.Nombre))
                p.Nombre = dto.Nombre.Trim();

            if (!string.IsNullOrWhiteSpace(dto.Categoria))
                p.Categoria = dto.Categoria.Trim();

            if (dto.Precio.HasValue)
                p.Precio = dto.Precio.Value;

            await _db.SaveChangesAsync();
            return Ok(p);
        }

        // POST: api/products/{id}/movements
        [HttpPost("{id:int}/movements")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CreateMovement(int id, StockMovementCreateDto dto)
        {
            var producto = await _db.Productos.FindAsync(id);
            if (producto == null) return NotFound("Producto no encontrado.");

            int delta = dto.Tipo switch
            {
                StockMovementType.Entrada => dto.Cantidad,
                StockMovementType.Salida => -dto.Cantidad,
                StockMovementType.Ajuste => dto.Cantidad, // puede ser + o -
                _ => 0
            };

            int nuevoStock = producto.Stock + delta;
            if (nuevoStock < 0)
                return BadRequest("El stock no puede quedar negativo.");

            // Actualizamos stock
            producto.Stock = nuevoStock;

            // Registramos movimiento
            var movimiento = new StockMovement
            {
                ProductoId = producto.Id,
                Tipo = dto.Tipo,
                Cantidad = dto.Cantidad,
                Motivo = dto.Motivo,
                Fecha = DateTime.UtcNow
            };

            _db.StockMovements.Add(movimiento);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                producto.Id,
                producto.Nombre,
                StockAnterior = nuevoStock - delta,
                StockActual = producto.Stock
            });
        }

        // GET: api/products/{id}/movements
        [HttpGet("{id:int}/movements")]
        [Authorize]
        public async Task<ActionResult> GetMovements(int id)
        {
            bool existe = await _db.Productos.AnyAsync(p => p.Id == id);
            if (!existe) return NotFound("Producto no encontrado.");

            var movimientos = await _db.StockMovements
                .Where(m => m.ProductoId == id)
                .OrderByDescending(m => m.Fecha)
                .Select(m => new
                {
                    m.Id,
                    m.Tipo,
                    m.Cantidad,
                    m.Motivo,
                    m.Fecha
                })
                .ToListAsync();

            return Ok(movimientos);
        }


    }
}