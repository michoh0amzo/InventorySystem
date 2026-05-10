using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public interface IReturnService
    {
        Task<IEnumerable<Return>> GetAllAsync(CancellationToken ct);
        Task<Return?> GetByIdAsync(int id, CancellationToken ct);
        Task<(Return? Return, string? Error)> CreateAsync(ReturnDTO dto, CancellationToken ct);
    }
}