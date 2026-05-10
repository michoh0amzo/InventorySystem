using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllAsync(CancellationToken ct);
        Task<Category?> GetByIdAsync(int id, CancellationToken ct);
        Task<Category> CreateAsync(Category category, CancellationToken ct);
        Task<bool> UpdateAsync(int id, Category category, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
    }
}