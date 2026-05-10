using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Models
{
    public class Promotion
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = null!;

        [MaxLength(500)]
        public string? Description { get; set; }

        public DiscountType DiscountType { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal DiscountValue { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation
        public ICollection<PromotionTarget> Targets { get; set; } = new List<PromotionTarget>();
    }
}