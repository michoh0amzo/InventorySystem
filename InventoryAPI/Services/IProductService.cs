using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public interface IProductService
    {
        Task<PagedResult<Product>> GetAllAsync(string? search, int? categoryId,
            int? supplierId, int page, int pageSize, CancellationToken ct);
        Task<Product?> GetByIdAsync(int id, CancellationToken ct);
        Task<Product?> GetByBarcodeAsync(string barcode, CancellationToken ct);
        Task<IEnumerable<Product>> GetLowStockAsync(CancellationToken ct);
        Task<Product> CreateAsync(Product product, CancellationToken ct);
        Task<bool> UpdateAsync(int id, Product product, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
        Task<(Product? Product, string? Error)> RegisterByBarcodeAsync(BarcodeRegisterDTO dto, CancellationToken ct);
    }
}