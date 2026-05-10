using InventoryAPI.DTOs;

namespace InventoryAPI.Services
{
    public interface IAuthService
    {
        Task<(AuthResponseDTO? Response, string? Error)> RegisterAsync(RegisterDTO dto);
        Task<(AuthResponseDTO? Response, string? Error)> LoginAsync(LoginDTO dto);
    }
}