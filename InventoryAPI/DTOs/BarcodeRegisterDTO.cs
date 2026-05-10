using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.DTOs
{
    public class BarcodeRegisterDTO
    {
        [Required]
        [MaxLength(100)]
        public string Barcode { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int InitialStock { get; set; } = 0;

        [Range(0, int.MaxValue)]
        public int LowStockThreshold { get; set; } = 5;

        [MaxLength(100)]
        public string? SKU { get; set; }

        public int? CategoryId { get; set; }
        public int? SupplierId { get; set; }
    }
}