using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Models
{
    public class Order
    {
        public int Id { get; set; }

        [MaxLength(200)]
        public string? CustomerName { get; set; }

        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public DateTime OrderDate { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public DateTime? FulfilledDate { get; set; }
        public DateTime? CancelledDate { get; set; }

        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}