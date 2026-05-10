using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Models
{
    public class BundleItem
    {
        public int Id { get; set; }

        public int BundleId { get; set; }
        public Bundle? Bundle { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}