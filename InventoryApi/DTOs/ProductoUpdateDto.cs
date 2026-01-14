using System.ComponentModel.DataAnnotations;

namespace InventoryApi.DTOs
{
    public class ProductoUpdateDto
    {
        public string? Nombre { get; set; }
        public string? Categoria { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? Precio { get; set; }
    }
}
