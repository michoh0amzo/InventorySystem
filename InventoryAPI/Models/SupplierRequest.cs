using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Models
{
    public enum SupplierRequestStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public class SupplierRequest
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string CompanyName { get; set; } = null!;

        [Required]
        [MaxLength(200)]
        public string ContactPerson { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        [MaxLength(1000)]
        public string? Message { get; set; }

        public SupplierRequestStatus Status { get; set; } = SupplierRequestStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ReviewedAt { get; set; }

        [MaxLength(500)]
        public string? ReviewNotes { get; set; }
    }
}