namespace InventoryAPI.Models
{
    public class PromotionTarget
    {
        public int Id { get; set; }

        public int PromotionId { get; set; }
        public Promotion? Promotion { get; set; }

        // Target can be a product, category or brand — only one will be set
        public int? ProductId { get; set; }
        public Product? Product { get; set; }

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        public int? BrandId { get; set; }
        public Brand? Brand { get; set; }
    }
}