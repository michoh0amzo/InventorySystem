using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly AppDbContext _context;

        public SupplierService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Supplier>> GetAllAsync(CancellationToken ct)
            => await _context.Suppliers
                .Include(s => s.Products)
                .ToListAsync(ct);

        public async Task<Supplier?> GetByIdAsync(int id, CancellationToken ct)
            => await _context.Suppliers
                .Include(s => s.Products)
                .FirstOrDefaultAsync(s => s.Id == id, ct);

        public async Task<Supplier> CreateAsync(Supplier supplier, CancellationToken ct)
        {
            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync(ct);
            return supplier;
        }

        public async Task<bool> UpdateAsync(int id, Supplier supplier, CancellationToken ct)
        {
            _context.Entry(supplier).State = EntityState.Modified;
            await _context.SaveChangesAsync(ct);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            var supplier = await _context.Suppliers.FindAsync(new object[] { id }, ct);
            if (supplier == null) return false;
            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync(ct);
            return true;
        }
    }
}