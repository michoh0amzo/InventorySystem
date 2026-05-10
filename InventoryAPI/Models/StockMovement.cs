using System;
using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Models
{
    public class StockMovement
    {
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }

        public Product Product { get; set; } = null!;

        [Required]
        public int QuantityChanged { get; set; } // positive or negative

        [Required]
        public DateTime Date { get; set; }

        public string Reason { get; set; } = string.Empty; // e.g., "Order Created", "Stock Correction"
    }
}