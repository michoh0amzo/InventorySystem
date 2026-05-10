namespace InventoryAPI.DTOs
{
    public class SummaryReportDTO
    {
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int FulfilledOrders { get; set; }
        public int CancelledOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalUnitsSold { get; set; }
        public decimal RevenueToday { get; set; }
        public decimal RevenueThisWeek { get; set; }
        public decimal RevenueThisMonth { get; set; }
        public int OrdersToday { get; set; }
        public int OrdersThisWeek { get; set; }
        public int OrdersThisMonth { get; set; }
    }

    public class TopProductDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? Category { get; set; }
        public int TotalUnitsSold { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class StockValueDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? Category { get; set; }
        public int Stock { get; set; }
        public decimal Price { get; set; }
        public decimal TotalValue { get; set; }
        public decimal GrandTotal { get; set; }
    }
}