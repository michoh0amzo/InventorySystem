using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync(CancellationToken ct)
            => await _context.Categories
                .Include(c => c.Products)
                .ToListAsync(ct);

        public async Task<Category?> GetByIdAsync(int id, CancellationToken ct)
            => await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id, ct);

        public async Task<Category> CreateAsync(Category category, CancellationToken ct)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync(ct);
            return category;
        }

        public async Task<bool> UpdateAsync(int id, Category category, CancellationToken ct)
        {
            _context.Entry(category).State = EntityState.Modified;
            await _context.SaveChangesAsync(ct);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            var category = await _context.Categories.FindAsync(new object[] { id }, ct);
            if (category == null) return false;
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync(ct);
            return true;
        }
    }
}