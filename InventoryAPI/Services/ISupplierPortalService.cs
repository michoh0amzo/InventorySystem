using InventoryAPI.DTOs;

namespace InventoryAPI.Services
{
    public interface ISupplierPortalService
    {
        Task<(bool Success, string? Error)> RegisterSupplierAccountAsync(SupplierPortalRegisterDTO dto);
        Task<IEnumerable<SupplierPurchaseOrderDTO>> GetMyPurchaseOrdersAsync(string userId);
        Task<(bool Success, string? Error)> ConfirmPurchaseOrderAsync(int poId, string userId, SupplierConfirmDTO dto);
    }
}