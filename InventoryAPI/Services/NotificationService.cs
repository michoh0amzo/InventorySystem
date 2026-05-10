using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public class NotificationService : INotificationService
    {
        private readonly AppDbContext _db;

        public NotificationService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Notification>> GetUnreadAsync()
            => await _db.Notifications
                .Include(n => n.Product)
                .ThenInclude(p => p!.Supplier)
                .Where(n => !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

        public async Task<IEnumerable<Notification>> GetAllAsync()
            => await _db.Notifications
                .Include(n => n.Product)
                .ThenInclude(p => p!.Supplier)
                .OrderByDescending(n => n.CreatedAt)
                .Take(50)
                .ToListAsync();

        public async Task<bool> MarkAsReadAsync(int id)
        {
            var notification = await _db.Notifications.FindAsync(id);
            if (notification == null) return false;
            notification.IsRead = true;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task MarkAllAsReadAsync()
        {
            var unread = await _db.Notifications
                .Where(n => !n.IsRead)
                .ToListAsync();
            foreach (var n in unread)
                n.IsRead = true;
            await _db.SaveChangesAsync();
        }

        public async Task<int> GetUnreadCountAsync()
            => await _db.Notifications.CountAsync(n => !n.IsRead);

        public async Task<QuickRestockResult> RestockFromNotificationAsync(
            int notificationId, QuickRestockDTO dto)
        {
            // Load notification with product and supplier
            var notification = await _db.Notifications
                .Include(n => n.Product)
                .ThenInclude(p => p!.Supplier)
                .FirstOrDefaultAsync(n => n.Id == notificationId);

            if (notification == null)
                return new QuickRestockResult { Error = "Notification not found." };

            if (notification.ProductId == null)
                return new QuickRestockResult { Error = "No product linked to this notification." };

            var product = notification.Product!;

            // Use linked supplier if not specified
            var supplierId = dto.SupplierId ?? product.SupplierId;

            // Create the purchase order
            var po = new PurchaseOrder
            {
                SupplierId = supplierId,
                OrderDate = DateTime.UtcNow,
                Status = PurchaseOrderStatus.Pending,
                Notes = $"Auto-generated from low stock alert — {product.Name}",
                Items = new List<PurchaseOrderItem>
                {
                    new PurchaseOrderItem
                    {
                        ProductId = product.Id,
                        Quantity = dto.Quantity,
                        CostPrice = product.Price
                    }
                }
            };

            _db.PurchaseOrders.Add(po);

            // Mark notification as read
            notification.IsRead = true;

            await _db.SaveChangesAsync();

            return new QuickRestockResult { PurchaseOrderId = po.Id };
        }
    }
}