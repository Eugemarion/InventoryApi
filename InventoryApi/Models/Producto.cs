using System.Collections.Generic;

namespace InventoryApi.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Sku { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Categoria { get; set; } = "General";
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public List<StockMovement> Movimientos { get; set; } = new();
    }
}
