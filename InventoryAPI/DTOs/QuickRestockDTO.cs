using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.DTOs
{
    public class QuickRestockDTO
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        public int? SupplierId { get; set; }
    }

    public class QuickRestockResult
    {
        public int? PurchaseOrderId { get; set; }
        public string? Error { get; set; }
    }
}