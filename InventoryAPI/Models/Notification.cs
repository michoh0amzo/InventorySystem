using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Models
{
    public class Notification
    {
        public int Id { get; set; }

        [Required]
        public string Type { get; set; } = null!;

        [Required]
        public string Message { get; set; } = null!;

        public int? ProductId { get; set; }
        public Product? Product { get; set; }

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}