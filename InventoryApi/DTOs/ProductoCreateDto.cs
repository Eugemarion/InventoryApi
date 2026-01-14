using System.ComponentModel.DataAnnotations;

namespace InventoryApi.DTOs
{
    public class ProductoCreateDto
    {
        [Required]
        public string Sku { get; set; } = "";

        [Required]
        public string Nombre { get; set; } = "";

        public string? Categoria { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Precio { get; set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; set; }
    }
}
