using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Models
{
    public class PurchaseOrder
    {
        public int Id { get; set; }

        public int? SupplierId { get; set; }
        public Supplier? Supplier { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public DateTime? ReceivedDate { get; set; }

        public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.Pending;

        [MaxLength(500)]
        public string? Notes { get; set; }

        // Supplier portal fields
        public bool? SupplierConfirmed { get; set; }
        public DateTime? SupplierConfirmedAt { get; set; }
        public DateTime? EstimatedDeliveryDate { get; set; }

        [MaxLength(500)]
        public string? SupplierNotes { get; set; }

        public List<PurchaseOrderItem> Items { get; set; } = new();
    }
}