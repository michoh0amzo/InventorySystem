using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public class BundleService : IBundleService
    {
        private readonly AppDbContext _db;

        public BundleService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<BundleDTO>> GetAllAsync()
        {
            return await _db.Bundles
                .Include(b => b.Items)
                .ThenInclude(i => i.Product)
                .OrderBy(b => b.Name)
                .Select(b => MapToDTO(b))
                .ToListAsync();
        }

        public async Task<BundleDTO?> GetByIdAsync(int id)
        {
            var bundle = await _db.Bundles
                .Include(b => b.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(b => b.Id == id);

            return bundle == null ? null : MapToDTO(bundle);
        }

        public async Task<IEnumerable<BundleDTO>> GetActiveAsync()
        {
            return await _db.Bundles
                .Include(b => b.Items)
                .ThenInclude(i => i.Product)
                .Where(b => b.IsActive)
                .OrderBy(b => b.Name)
                .Select(b => MapToDTO(b))
                .ToListAsync();
        }

        public async Task<BundleDTO> CreateAsync(CreateBundleDTO dto)
        {
            // Validate all products exist
            var productIds = dto.Items.Select(i => i.ProductId).ToList();
            var products = await _db.Products
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync();

            var missing = productIds.FirstOrDefault(id => !products.Any(p => p.Id == id));
            if (missing != 0)
                throw new Exception($"Product ID {missing} not found");

            var bundle = new Bundle
            {
                Name = dto.Name,
                Description = dto.Description,
                BundlePrice = dto.BundlePrice,
                IsActive = true,
                Items = dto.Items.Select(i => new BundleItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity
                }).ToList()
            };

            _db.Bundles.Add(bundle);
            await _db.SaveChangesAsync();

            return (await GetByIdAsync(bundle.Id))!;
        }

        public async Task<BundleDTO?> UpdateAsync(int id, CreateBundleDTO dto)
        {
            var bundle = await _db.Bundles
                .Include(b => b.Items)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (bundle == null) return null;

            bundle.Name = dto.Name;
            bundle.Description = dto.Description;
            bundle.BundlePrice = dto.BundlePrice;

            // Replace items
            _db.BundleItems.RemoveRange(bundle.Items);
            bundle.Items = dto.Items.Select(i => new BundleItem
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity
            }).ToList();

            await _db.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var bundle = await _db.Bundles.FindAsync(id);
            if (bundle == null) return false;

            _db.Bundles.Remove(bundle);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ToggleActiveAsync(int id)
        {
            var bundle = await _db.Bundles.FindAsync(id);
            if (bundle == null) return false;

            bundle.IsActive = !bundle.IsActive;
            await _db.SaveChangesAsync();
            return true;
        }

        private static BundleDTO MapToDTO(Bundle b)
        {
            var originalTotal = b.Items.Sum(i =>
                (i.Product?.Price ?? 0) * i.Quantity);

            return new BundleDTO
            {
                Id = b.Id,
                Name = b.Name,
                Description = b.Description,
                BundlePrice = b.BundlePrice,
                IsActive = b.IsActive,
                OriginalTotal = originalTotal,
                Savings = originalTotal - b.BundlePrice,
                Items = b.Items.Select(i => new BundleItemDTO
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product?.Name,
                    ProductPrice = i.Product?.Price ?? 0,
                    Quantity = i.Quantity
                }).ToList()
            };
        }
    }
}