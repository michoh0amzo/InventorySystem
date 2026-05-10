using InventoryAPI.DTOs;

namespace InventoryAPI.Services
{
    public interface IRegistrationService
    {
        Task<(bool Success, string? Error)> RegisterCustomerAsync(CustomerRegisterDTO dto);
        Task<(bool Success, string? Error)> CreateStaffAsync(StaffCreateDTO dto);
        Task<(bool Success, string? Error)> SubmitSupplierRequestAsync(SupplierRequestDTO dto);
        Task<IEnumerable<SupplierRequestResponseDTO>> GetSupplierRequestsAsync();
        Task<(bool Success, string? Error)> ReviewSupplierRequestAsync(int id, ReviewSupplierRequestDTO dto);
        Task<(bool Success, string? Error)> ChangePasswordAsync(string userId, ChangePasswordDTO dto);
        Task<(bool Success, string? Error)> ForgotPasswordAsync(ForgotPasswordDTO dto);
        Task<(bool Success, string? Error)> ResetPasswordAsync(ResetPasswordDTO dto);
    }
}