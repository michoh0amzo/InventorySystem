using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = null!;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative")]
        public int Stock { get; set; } = 0;

        [MaxLength(100)]
        public string? SKU { get; set; }

        [MaxLength(100)]
        public string? Barcode { get; set; }

        [Range(0, int.MaxValue)]
        public int LowStockThreshold { get; set; } = 5;

        // FK to Category
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        // FK to Supplier
        public int? SupplierId { get; set; }
        public Supplier? Supplier { get; set; }

        // FK to Department (Phase 2)
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }

        // FK to Brand (Phase 2)
        public int? BrandId { get; set; }
        public Brand? Brand { get; set; }
    }
}