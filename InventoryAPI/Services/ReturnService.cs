using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public class ReturnService : IReturnService
    {
        private readonly AppDbContext _context;

        public ReturnService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Return>> GetAllAsync(CancellationToken ct)
            => await _context.Returns
                .Include(r => r.OrderItem)
                .ThenInclude(oi => oi!.Product)
                .OrderByDescending(r => r.Date)
                .ToListAsync(ct);

        public async Task<Return?> GetByIdAsync(int id, CancellationToken ct)
            => await _context.Returns
                .Include(r => r.OrderItem)
                .ThenInclude(oi => oi!.Product)
                .FirstOrDefaultAsync(r => r.Id == id, ct);

        public async Task<(Return? Return, string? Error)> CreateAsync(ReturnDTO dto, CancellationToken ct)
        {
            // Load the order item with its order and product
            var orderItem = await _context.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.Product)
                .FirstOrDefaultAsync(oi => oi.Id == dto.OrderItemId, ct);

            if (orderItem == null)
                return (null, $"Order item ID {dto.OrderItemId} not found.");

            // Only allow returns on fulfilled orders
            if (orderItem.Order.Status != OrderStatus.Fulfilled)
                return (null, "Returns can only be made on fulfilled orders.");

            // Check if this order item was already returned
            var alreadyReturned = await _context.Returns
                .AnyAsync(r => r.OrderItemId == dto.OrderItemId, ct);
            if (alreadyReturned)
                return (null, "This order item has already been returned.");

            // Validate refund amount doesn't exceed original paid amount
            var maxRefund = orderItem.Quantity * orderItem.UnitPrice;
            if (dto.RefundAmount > maxRefund)
                return (null, $"Refund amount cannot exceed the original paid amount of {maxRefund:C}.");

            // Restore stock
            var product = await _context.Products.FindAsync(
                new object[] { orderItem.ProductId }, ct);
            product!.Stock += orderItem.Quantity;

            // Log stock movement
            var stockMovement = new StockMovement
            {
                ProductId = orderItem.ProductId,
                QuantityChanged = orderItem.Quantity,
                Date = DateTime.UtcNow,
                Reason = $"Return — Order #{orderItem.OrderId}, Item #{orderItem.Id}"
            };

            // Create the return record
            var @return = new Return
            {
                OrderItemId = dto.OrderItemId,
                Reason = dto.Reason,
                RefundAmount = dto.RefundAmount,
                Date = DateTime.UtcNow
            };

            _context.Returns.Add(@return);
            _context.StockMovements.Add(stockMovement);
            await _context.SaveChangesAsync(ct);

            return (@return, null);
        }
    }
}