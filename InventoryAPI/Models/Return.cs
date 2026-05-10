using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Models
{
    public class Return
    {
        public int Id { get; set; }

        public int OrderItemId { get; set; }
        public OrderItem? OrderItem { get; set; }

        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal RefundAmount { get; set; }

        public DateTime Date { get; set; } = DateTime.UtcNow;
    }
}