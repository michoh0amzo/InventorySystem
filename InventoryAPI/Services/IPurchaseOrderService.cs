using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public interface IPurchaseOrderService
    {
        Task<IEnumerable<PurchaseOrder>> GetAllAsync(CancellationToken ct);
        Task<PurchaseOrder?> GetByIdAsync(int id, CancellationToken ct);
        Task<(PurchaseOrder? PurchaseOrder, string? Error)> CreateAsync(PurchaseOrderDTO dto, CancellationToken ct);
        Task<(bool Success, string? Error)> ReceiveAsync(int id, CancellationToken ct);
        Task<(bool Success, string? Error)> CancelAsync(int id, CancellationToken ct);
    }
}