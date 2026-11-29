using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public class PurchaseOrderService : IPurchaseOrderService
    {
        private readonly AppDbContext _context;

        public PurchaseOrderService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PurchaseOrder>> GetAllAsync(CancellationToken ct)
            => await _context.PurchaseOrders
                .Include(po => po.Supplier)
                .Include(po => po.Items)
                .ThenInclude(i => i.Product)
                .OrderByDescending(po => po.OrderDate)
                .ToListAsync(ct);

        public async Task<PurchaseOrder?> GetByIdAsync(int id, CancellationToken ct)
            => await _context.PurchaseOrders
                .Include(po => po.Supplier)
                .Include(po => po.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(po => po.Id == id, ct);

        public async Task<(PurchaseOrder? PurchaseOrder, string? Error)> CreateAsync(
            PurchaseOrderDTO dto, CancellationToken ct)
        {
            // Validate supplier if provided
            if (dto.SupplierId.HasValue)
            {
                var supplierExists = await _context.Suppliers
                    .AnyAsync(s => s.Id == dto.SupplierId.Value, ct);
                if (!supplierExists)
                    return (null, $"Supplier ID {dto.SupplierId} not found.");
            }

            // Validate all products exist in one query
            var productIds = dto.Items.Select(i => i.ProductId).ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync(ct);

            var missingId = productIds.FirstOrDefault(id => !products.Any(p => p.Id == id));
            if (missingId != 0)
                return (null, $"Product ID {missingId} not found.");

            var purchaseOrder = new PurchaseOrder
            {
                SupplierId = dto.SupplierId,
                OrderDate = DateTime.UtcNow,
                Status = PurchaseOrderStatus.Pending,
                Notes = dto.Notes,
                Items = dto.Items.Select(i => new PurchaseOrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    CostPrice = i.CostPrice
                }).ToList()
            };

            _context.PurchaseOrders.Add(purchaseOrder);
            await _context.SaveChangesAsync(ct);

            return (purchaseOrder, null);
        }

        public async Task<(bool Success, string? Error)> ReceiveAsync(int id, CancellationToken ct)
        {
            // Match the isolation used by QR receiving to prevent double receipt.
            await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
            var purchaseOrder = await _context.PurchaseOrders
                .Include(po => po.Items)
                .FirstOrDefaultAsync(po => po.Id == id, ct);

            if (purchaseOrder == null)
                return (false, "Purchase order not found.");

            if (purchaseOrder.Status == PurchaseOrderStatus.Received)
                return (false, "Purchase order already received.");

            if (purchaseOrder.Status == PurchaseOrderStatus.Cancelled)
                return (false, "Cannot receive a cancelled purchase order.");

            // Fetch all products in one query
            var productIds = purchaseOrder.Items.Select(i => i.ProductId).ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync(ct);

            var stockMovements = new List<StockMovement>();

            foreach (var item in purchaseOrder.Items)
            {
                var product = products.First(p => p.Id == item.ProductId);
                if (item.Quantity <= 0 || (long)product.Stock + item.Quantity > int.MaxValue)
                    return (false, "Invalid incoming quantity or stock limit exceeded.");
                product.Stock += item.Quantity;

                stockMovements.Add(new StockMovement
                {
                    ProductId = item.ProductId,
                    QuantityChanged = item.Quantity,
                    Date = DateTime.UtcNow,
                    Reason = $"Purchase Order #{purchaseOrder.Id} Received"
                });
            }

            purchaseOrder.Status = PurchaseOrderStatus.Received;
            purchaseOrder.ReceivedDate = DateTime.UtcNow;

            _context.StockMovements.AddRange(stockMovements);
            try
            {
                await _context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
            }
            catch (DbUpdateException) { return (false, "Order or stock changed. Refresh and try again."); }
            catch (Npgsql.PostgresException ex) when (ex.SqlState == "40001")
            { return (false, "Concurrent stock update. Refresh and try again."); }

            return (true, null);
        }

        public async Task<(bool Success, string? Error)> CancelAsync(int id, CancellationToken ct)
        {
            var purchaseOrder = await _context.PurchaseOrders
                .FindAsync(new object[] { id }, ct);

            if (purchaseOrder == null)
                return (false, "Purchase order not found.");

            if (purchaseOrder.Status == PurchaseOrderStatus.Received)
                return (false, "Cannot cancel an already received purchase order.");

            if (purchaseOrder.Status == PurchaseOrderStatus.Cancelled)
                return (false, "Purchase order is already cancelled.");

            purchaseOrder.Status = PurchaseOrderStatus.Cancelled;
            await _context.SaveChangesAsync(ct);

            return (true, null);
        }
    }
}