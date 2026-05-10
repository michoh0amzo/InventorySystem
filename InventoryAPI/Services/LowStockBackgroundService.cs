using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public class LowStockBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<LowStockBackgroundService> _logger;

        public LowStockBackgroundService(
            IServiceScopeFactory scopeFactory,
            ILogger<LowStockBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Low stock background service started");

            while (!stoppingToken.IsCancellationRequested)
            {
                await CheckLowStockAsync();
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }

        private async Task CheckLowStockAsync()
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                // Get all low stock products
                var lowStockProducts = await db.Products
                    .Include(p => p.Supplier)
                    .Where(p => p.Stock <= p.LowStockThreshold)
                    .ToListAsync();

                foreach (var product in lowStockProducts)
                {
                    // Check if unread notification already exists for this product
                    var exists = await db.Notifications
                        .AnyAsync(n =>
                            n.ProductId == product.Id &&
                            n.Type == "LowStock" &&
                            !n.IsRead);

                    if (!exists)
                    {
                        var message = product.Stock == 0
                            ? $"{product.Name} is out of stock!"
                            : $"{product.Name} is running low — {product.Stock} units left (threshold: {product.LowStockThreshold})";

                        db.Notifications.Add(new Notification
                        {
                            Type = "LowStock",
                            Message = message,
                            ProductId = product.Id,
                            IsRead = false,
                            CreatedAt = DateTime.UtcNow
                        });

                        _logger.LogInformation("Low stock notification created for {Product}", product.Name);
                    }
                }

                await db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking low stock");
            }
        }
    }
}