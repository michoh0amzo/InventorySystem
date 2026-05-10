using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.DTOs
{
    public class PurchaseOrderDTO
    {
        public int? SupplierId { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        [Required]
        public List<PurchaseOrderItemDTO> Items { get; set; } = new();
    }

    public class PurchaseOrderItemDTO
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Cost price cannot be negative")]
        public decimal CostPrice { get; set; }
    }
}