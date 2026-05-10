using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.DTOs
{
    public class SupplierPortalRegisterDTO
    {
        [Required]
        [MaxLength(100)]
        public string Username { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = null!;

        [Required]
        public int SupplierId { get; set; }
    }

    public class SupplierPurchaseOrderDTO
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = null!;
        public string? Notes { get; set; }
        public bool? SupplierConfirmed { get; set; }
        public DateTime? SupplierConfirmedAt { get; set; }
        public DateTime? EstimatedDeliveryDate { get; set; }
        public string? SupplierNotes { get; set; }
        public List<SupplierPurchaseOrderItemDTO> Items { get; set; } = new();
    }

    public class SupplierPurchaseOrderItemDTO
    {
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal CostPrice { get; set; }
    }

    public class SupplierConfirmDTO
    {
        [Required]
        public bool Confirmed { get; set; }

        public DateTime? EstimatedDeliveryDate { get; set; }

        [MaxLength(500)]
        public string? SupplierNotes { get; set; }
    }
}