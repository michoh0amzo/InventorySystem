using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public interface IPromotionService
    {
        Task<IEnumerable<PromotionDTO>> GetAllAsync();
        Task<PromotionDTO?> GetByIdAsync(int id);
        Task<IEnumerable<PromotionDTO>> GetActiveAsync();
        Task<PromotionDTO> CreateAsync(CreatePromotionDTO dto);
        Task<PromotionDTO?> UpdateAsync(int id, CreatePromotionDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<decimal> CalculateDiscountAsync(int productId, decimal unitPrice);
        Task<string?> GetApplicablePromotionNameAsync(int productId);
    }
}