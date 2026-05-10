using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public interface ICustomerService
    {
        Task<IEnumerable<Customer>> GetAllAsync(CancellationToken ct);
        Task<Customer?> GetByIdAsync(int id, CancellationToken ct);
        Task<IEnumerable<Order>> GetOrdersAsync(int customerId, CancellationToken ct);
        Task<Customer> CreateAsync(Customer customer, CancellationToken ct);
        Task<bool> UpdateAsync(int id, Customer customer, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
    }
}