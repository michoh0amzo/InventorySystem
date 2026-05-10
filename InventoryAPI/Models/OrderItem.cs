using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        [Required]
        public int Quantity { get; set; }

        [Required]
        public decimal UnitPrice { get; set; }

        // Discount tracking (Phase 2)
        public decimal DiscountAmount { get; set; } = 0;
        public string? PromotionName { get; set; }

        // Foreign key to Order
        [Required]
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;
        // Custom price fields
        public decimal? CustomPrice { get; set; }

        [MaxLength(200)]
        public string? CustomPriceNote { get; set; }
    }
}