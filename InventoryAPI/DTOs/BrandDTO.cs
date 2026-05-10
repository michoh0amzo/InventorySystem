using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.DTOs
{
    public class BrandDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public int ProductCount { get; set; }
    }

    public class CreateBrandDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [MaxLength(500)]
        public string? Description { get; set; }
    }

    public class UpdateBrandDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [MaxLength(500)]
        public string? Description { get; set; }
    }
}