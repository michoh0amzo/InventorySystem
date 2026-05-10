using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.DTOs
{
    public class OrderDTO
    {
        // Either CustomerId OR CustomerName must be provided
        public int? CustomerId { get; set; }

        [MaxLength(200)]
        public string? CustomerName { get; set; }

        [Required]
        public List<OrderItemDTO> Items { get; set; } = new();
    }

    public class OrderItemDTO
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        // Custom price override (e.g. friend discount)
        [Range(0, double.MaxValue)]
        public decimal? CustomPrice { get; set; }

        [MaxLength(200)]
        public string? CustomPriceNote { get; set; }
    }
}