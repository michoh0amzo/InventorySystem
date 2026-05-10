using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Models
{
    public class Supplier
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? ContactPerson { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(200)]
        [EmailAddress]
        public string? Email { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        // Linked portal account
        public string? PortalUserId { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}