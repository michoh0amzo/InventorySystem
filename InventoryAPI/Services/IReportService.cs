using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public interface IReportService
    {
        Task<SummaryReportDTO> GetSummaryAsync(CancellationToken ct);
        Task<IEnumerable<TopProductDTO>> GetTopProductsAsync(int top, CancellationToken ct);
        Task<IEnumerable<StockValueDTO>> GetStockValueAsync(CancellationToken ct);
        Task<IEnumerable<StockMovement>> GetRecentActivityAsync(int count, CancellationToken ct);
    }
}