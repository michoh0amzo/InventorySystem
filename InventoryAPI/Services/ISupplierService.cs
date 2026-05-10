using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public interface ISupplierService
    {
        Task<IEnumerable<Supplier>> GetAllAsync(CancellationToken ct);
        Task<Supplier?> GetByIdAsync(int id, CancellationToken ct);
        Task<Supplier> CreateAsync(Supplier supplier, CancellationToken ct);
        Task<bool> UpdateAsync(int id, Supplier supplier, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
    }
}