using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public class BrandService : IBrandService
    {
        private readonly AppDbContext _db;

        public BrandService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<BrandDTO>> GetAllAsync()
        {
            return await _db.Brands
                .Select(b => new BrandDTO
                {
                    Id = b.Id,
                    Name = b.Name,
                    Description = b.Description,
                    ProductCount = b.Products.Count
                })
                .OrderBy(b => b.Name)
                .ToListAsync();
        }

        public async Task<BrandDTO?> GetByIdAsync(int id)
        {
            var b = await _db.Brands
                .Include(b => b.Products)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (b == null) return null;

            return new BrandDTO
            {
                Id = b.Id,
                Name = b.Name,
                Description = b.Description,
                ProductCount = b.Products.Count
            };
        }

        public async Task<BrandDTO> CreateAsync(CreateBrandDTO dto)
        {
            var brand = new Brand
            {
                Name = dto.Name,
                Description = dto.Description
            };

            _db.Brands.Add(brand);
            await _db.SaveChangesAsync();

            return new BrandDTO
            {
                Id = brand.Id,
                Name = brand.Name,
                Description = brand.Description,
                ProductCount = 0
            };
        }

        public async Task<BrandDTO?> UpdateAsync(int id, UpdateBrandDTO dto)
        {
            var brand = await _db.Brands
                .Include(b => b.Products)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (brand == null) return null;

            brand.Name = dto.Name;
            brand.Description = dto.Description;

            await _db.SaveChangesAsync();

            return new BrandDTO
            {
                Id = brand.Id,
                Name = brand.Name,
                Description = brand.Description,
                ProductCount = brand.Products.Count
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var brand = await _db.Brands.FindAsync(id);
            if (brand == null) return false;

            _db.Brands.Remove(brand);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}