using InventoryAPI.DTOs;

namespace InventoryAPI.Services
{
    public interface IBundleService
    {
        Task<IEnumerable<BundleDTO>> GetAllAsync();
        Task<BundleDTO?> GetByIdAsync(int id);
        Task<IEnumerable<BundleDTO>> GetActiveAsync();
        Task<BundleDTO> CreateAsync(CreateBundleDTO dto);
        Task<BundleDTO?> UpdateAsync(int id, CreateBundleDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ToggleActiveAsync(int id);
    }
}