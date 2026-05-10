using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;
        private readonly IPromotionService _promotionService;
        public OrderService(AppDbContext context, IPromotionService promotionService)
        {
            _context = context;
            _promotionService = promotionService;
        }

        public async Task<IEnumerable<Order>> GetAllAsync(CancellationToken ct)
            => await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .ToListAsync(ct);

        public async Task<Order?> GetByIdAsync(int id, CancellationToken ct)
            => await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id, ct);

        public async Task<(Order? Order, string? Error)> CreateAsync(OrderDTO dto, CancellationToken ct)
        {
            if (dto.CustomerId == null && string.IsNullOrWhiteSpace(dto.CustomerName))
                return (null, "Either CustomerId or CustomerName must be provided.");

            if (dto.CustomerId.HasValue)
            {
                var customerExists = await _context.Customers
                    .AnyAsync(c => c.Id == dto.CustomerId.Value, ct);
                if (!customerExists)
                    return (null, $"Customer ID {dto.CustomerId} not found.");
            }

            var productIds = dto.Items.Select(i => i.ProductId).ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync(ct);

            var missingId = productIds.FirstOrDefault(id => !products.Any(p => p.Id == id));
            if (missingId != 0)
                return (null, $"Product ID {missingId} not found.");

            var order = new Order
            {
                CustomerId = dto.CustomerId,
                CustomerName = dto.CustomerId == null ? dto.CustomerName : null,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                OrderItems = new List<OrderItem>()
            };

            var stockMovements = new List<StockMovement>();

            foreach (var item in dto.Items)
            {
                var product = products.First(p => p.Id == item.ProductId);

                if (product.Stock < item.Quantity)
                    return (null, $"Not enough stock for '{product.Name}'. Available: {product.Stock}");

                product.Stock -= item.Quantity;

                // Use custom price if provided, otherwise use product price
                var unitPrice = item.CustomPrice.HasValue && item.CustomPrice.Value > 0
                    ? item.CustomPrice.Value
                    : product.Price;

                // Check for active promotions (only if no custom price)
                var discount = item.CustomPrice.HasValue ? 0
                    : await _promotionService.CalculateDiscountAsync(item.ProductId, product.Price);
                var promotionName = item.CustomPrice.HasValue ? null
                    : await _promotionService.GetApplicablePromotionNameAsync(item.ProductId);

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = unitPrice,
                    DiscountAmount = discount,
                    PromotionName = promotionName,
                    CustomPrice = item.CustomPrice,
                    CustomPriceNote = item.CustomPriceNote
                });

                stockMovements.Add(new StockMovement
                {
                    ProductId = item.ProductId,
                    QuantityChanged = -item.Quantity,
                    Date = DateTime.UtcNow,
                    Reason = "Order Created"
                });
            }

            _context.Orders.Add(order);
            _context.StockMovements.AddRange(stockMovements);
            await _context.SaveChangesAsync(ct);

            return (order, null);
        }

        public async Task<(bool Success, string? Error)> FulfilAsync(int id, CancellationToken ct)
        {
            var order = await _context.Orders.FindAsync(new object[] { id }, ct);

            if (order == null)
                return (false, "Order not found.");

            if (order.Status == OrderStatus.Cancelled)
                return (false, "Cannot fulfil a cancelled order.");

            if (order.Status == OrderStatus.Fulfilled)
                return (false, "Order is already fulfilled.");

            order.Status = OrderStatus.Fulfilled;
            order.FulfilledDate = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> CancelAsync(int id, CancellationToken ct)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id, ct);

            if (order == null)
                return (false, "Order not found.");

            if (order.Status == OrderStatus.Cancelled)
                return (false, "Order is already cancelled.");

            if (order.Status == OrderStatus.Fulfilled)
                return (false, "Cannot cancel an already fulfilled order.");

            // Restore stock for each item
            var productIds = order.OrderItems.Select(oi => oi.ProductId).ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync(ct);

            var stockMovements = new List<StockMovement>();

            foreach (var item in order.OrderItems)
            {
                var product = products.First(p => p.Id == item.ProductId);
                product.Stock += item.Quantity;

                stockMovements.Add(new StockMovement
                {
                    ProductId = item.ProductId,
                    QuantityChanged = item.Quantity,
                    Date = DateTime.UtcNow,
                    Reason = $"Order #{order.Id} Cancelled"
                });
            }

            order.Status = OrderStatus.Cancelled;
            order.CancelledDate = DateTime.UtcNow;

            _context.StockMovements.AddRange(stockMovements);
            await _context.SaveChangesAsync(ct);

            return (true, null);
        }

        public async Task<IEnumerable<StockMovement>> GetStockMovementsAsync(int? productId, CancellationToken ct)
        {
            var query = _context.StockMovements
                .Include(sm => sm.Product)
                .AsQueryable();

            if (productId.HasValue)
                query = query.Where(sm => sm.ProductId == productId.Value);

            return await query.OrderByDescending(sm => sm.Date).ToListAsync(ct);
        }
    }
}