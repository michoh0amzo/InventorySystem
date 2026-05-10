using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Models
{
    public class Bundle
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = null!;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal BundlePrice { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<BundleItem> Items { get; set; } = new List<BundleItem>();
    }
}