using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetAllAsync(CancellationToken ct);
        Task<Order?> GetByIdAsync(int id, CancellationToken ct);
        Task<(Order? Order, string? Error)> CreateAsync(OrderDTO dto, CancellationToken ct);
        Task<(bool Success, string? Error)> FulfilAsync(int id, CancellationToken ct);
        Task<(bool Success, string? Error)> CancelAsync(int id, CancellationToken ct);
        Task<IEnumerable<StockMovement>> GetStockMovementsAsync(int? productId, CancellationToken ct);
    }
}