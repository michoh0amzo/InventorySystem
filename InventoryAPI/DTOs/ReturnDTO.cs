using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.DTOs
{
    public class ReturnDTO
    {
        [Required]
        public int OrderItemId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "Refund amount cannot be negative")]
        public decimal RefundAmount { get; set; }
    }
}