using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.DTOs
{
    public class BundleDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal BundlePrice { get; set; }
        public bool IsActive { get; set; }
        public decimal OriginalTotal { get; set; }
        public decimal Savings { get; set; }
        public List<BundleItemDTO> Items { get; set; } = new();
    }

    public class BundleItemDTO
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public int Quantity { get; set; }
    }

    public class CreateBundleDTO
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = null!;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal BundlePrice { get; set; }

        [Required]
        public List<CreateBundleItemDTO> Items { get; set; } = new();
    }

    public class CreateBundleItemDTO
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}