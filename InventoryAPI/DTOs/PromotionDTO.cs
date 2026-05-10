using System.ComponentModel.DataAnnotations;
using InventoryAPI.Models;

namespace InventoryAPI.DTOs
{
    public class PromotionDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public DiscountType DiscountType { get; set; }
        public decimal DiscountValue { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsCurrentlyActive { get; set; }
        public List<PromotionTargetDTO> Targets { get; set; } = new();
    }

    public class PromotionTargetDTO
    {
        public int Id { get; set; }
        public int? ProductId { get; set; }
        public string? ProductName { get; set; }
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int? BrandId { get; set; }
        public string? BrandName { get; set; }
    }

    public class CreatePromotionDTO
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = null!;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        public DiscountType DiscountType { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal DiscountValue { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public List<CreatePromotionTargetDTO> Targets { get; set; } = new();
    }

    public class CreatePromotionTargetDTO
    {
        public int? ProductId { get; set; }
        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }
    }
}