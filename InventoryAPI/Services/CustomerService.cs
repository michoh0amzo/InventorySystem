using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly AppDbContext _context;

        public CustomerService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Customer>> GetAllAsync(CancellationToken ct)
            => await _context.Customers.ToListAsync(ct);

        public async Task<Customer?> GetByIdAsync(int id, CancellationToken ct)
            => await _context.Customers
                .FirstOrDefaultAsync(c => c.Id == id, ct);

        public async Task<IEnumerable<Order>> GetOrdersAsync(int customerId, CancellationToken ct)
            => await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync(ct);

        public async Task<Customer> CreateAsync(Customer customer, CancellationToken ct)
        {
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync(ct);
            return customer;
        }

        public async Task<bool> UpdateAsync(int id, Customer customer, CancellationToken ct)
        {
            _context.Entry(customer).State = EntityState.Modified;
            await _context.SaveChangesAsync(ct);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            var customer = await _context.Customers.FindAsync(new object[] { id }, ct);
            if (customer == null) return false;
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync(ct);
            return true;
        }
    }
}