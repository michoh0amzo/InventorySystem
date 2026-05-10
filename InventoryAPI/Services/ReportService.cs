using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public class ReportService : IReportService
    {
        private readonly AppDbContext _context;

        public ReportService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<SummaryReportDTO> GetSummaryAsync(CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            var startOfDay = now.Date;
            var startOfWeek = now.Date.AddDays(-(int)now.DayOfWeek);
            var startOfMonth = new DateTime(now.Year, now.Month, 1);

            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .ToListAsync(ct);

            var fulfilledOrders = orders
                .Where(o => o.Status == OrderStatus.Fulfilled)
                .ToList();

            return new SummaryReportDTO
            {
                TotalOrders = orders.Count,
                PendingOrders = orders.Count(o => o.Status == OrderStatus.Pending),
                FulfilledOrders = fulfilledOrders.Count,
                CancelledOrders = orders.Count(o => o.Status == OrderStatus.Cancelled),
                TotalRevenue = fulfilledOrders
                    .SelectMany(o => o.OrderItems)
                    .Sum(oi => oi.Quantity * oi.UnitPrice),
                TotalUnitsSold = fulfilledOrders
                    .SelectMany(o => o.OrderItems)
                    .Sum(oi => oi.Quantity),
                RevenueToday = fulfilledOrders
                    .Where(o => o.FulfilledDate >= startOfDay)
                    .SelectMany(o => o.OrderItems)
                    .Sum(oi => oi.Quantity * oi.UnitPrice),
                RevenueThisWeek = fulfilledOrders
                    .Where(o => o.FulfilledDate >= startOfWeek)
                    .SelectMany(o => o.OrderItems)
                    .Sum(oi => oi.Quantity * oi.UnitPrice),
                RevenueThisMonth = fulfilledOrders
                    .Where(o => o.FulfilledDate >= startOfMonth)
                    .SelectMany(o => o.OrderItems)
                    .Sum(oi => oi.Quantity * oi.UnitPrice),
                OrdersToday = orders.Count(o => o.OrderDate >= startOfDay),
                OrdersThisWeek = orders.Count(o => o.OrderDate >= startOfWeek),
                OrdersThisMonth = orders.Count(o => o.OrderDate >= startOfMonth)
            };
        }

        public async Task<IEnumerable<TopProductDTO>> GetTopProductsAsync(
            int top, CancellationToken ct)
        {
            return await _context.OrderItems
                .Include(oi => oi.Product)
                .ThenInclude(p => p!.Category)
                .Include(oi => oi.Order)
                .Where(oi => oi.Order.Status == OrderStatus.Fulfilled)
                .GroupBy(oi => new
                {
                    oi.ProductId,
                    oi.Product!.Name,
                    CategoryName = oi.Product.Category != null
                        ? oi.Product.Category.Name : null
                })
                .Select(g => new TopProductDTO
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.Name,
                    Category = g.Key.CategoryName,
                    TotalUnitsSold = g.Sum(oi => oi.Quantity),
                    TotalRevenue = g.Sum(oi => oi.Quantity * oi.UnitPrice)
                })
                .OrderByDescending(p => p.TotalUnitsSold)
                .Take(top)
                .ToListAsync(ct);
        }

        public async Task<IEnumerable<StockValueDTO>> GetStockValueAsync(CancellationToken ct)
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .OrderBy(p => p.Name)
                .ToListAsync(ct);

            var grandTotal = products.Sum(p => p.Stock * p.Price);

            return products.Select(p => new StockValueDTO
            {
                ProductId = p.Id,
                ProductName = p.Name,
                Category = p.Category?.Name,
                Stock = p.Stock,
                Price = p.Price,
                TotalValue = p.Stock * p.Price,
                GrandTotal = grandTotal
            });
        }

        public async Task<IEnumerable<StockMovement>> GetRecentActivityAsync(
            int count, CancellationToken ct)
            => await _context.StockMovements
                .Include(sm => sm.Product)
                .OrderByDescending(sm => sm.Date)
                .Take(count)
                .ToListAsync(ct);
    }
}