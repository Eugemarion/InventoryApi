using System.ComponentModel.DataAnnotations;
using InventoryApi.Models;

namespace InventoryApi.DTOs
{
    public class StockMovementCreateDto
    {
        [Required]
        public StockMovementType Tipo { get; set; }

        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }

        public string? Motivo { get; set; }
    }
}
