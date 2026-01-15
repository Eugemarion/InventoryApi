using System.ComponentModel.DataAnnotations;

namespace InventoryApi.Models
{
    public class StockMovement
    {
        public int Id { get; set; }

        // FK
        public int ProductoId { get; set; }

        // Navegación
        public Producto? Producto { get; set; }

        public StockMovementType Tipo { get; set; }

        /// <summary>
        /// Cantidad del movimiento.
        /// Reglas:
        /// - Entrada: positiva
        /// - Salida: positiva
        /// - Ajuste: puede ser positiva o negativa (delta)
        /// </summary>
        public int Cantidad { get; set; }

        [MaxLength(200)]
        public string? Motivo { get; set; }

        public DateTime Fecha { get; set; } = DateTime.UtcNow;
    }
}
