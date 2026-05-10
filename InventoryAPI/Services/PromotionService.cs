using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public class PromotionService : IPromotionService
    {
        private readonly AppDbContext _db;

        public PromotionService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<PromotionDTO>> GetAllAsync()
        {
            var now = DateTime.UtcNow;
            return await _db.Promotions
                .Include(p => p.Targets)
                .ThenInclude(t => t.Product)
                .Include(p => p.Targets)
                .ThenInclude(t => t.Category)
                .Include(p => p.Targets)
                .ThenInclude(t => t.Brand)
                .OrderByDescending(p => p.StartDate)
                .Select(p => new PromotionDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    DiscountType = p.DiscountType,
                    DiscountValue = p.DiscountValue,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    IsActive = p.IsActive,
                    IsCurrentlyActive = p.IsActive && p.StartDate <= now && p.EndDate >= now,
                    Targets = p.Targets.Select(t => new PromotionTargetDTO
                    {
                        Id = t.Id,
                        ProductId = t.ProductId,
                        ProductName = t.Product != null ? t.Product.Name : null,
                        CategoryId = t.CategoryId,
                        CategoryName = t.Category != null ? t.Category.Name : null,
                        BrandId = t.BrandId,
                        BrandName = t.Brand != null ? t.Brand.Name : null
                    }).ToList()
                })
                .ToListAsync();
        }

        public async Task<PromotionDTO?> GetByIdAsync(int id)
        {
            var now = DateTime.UtcNow;
            var p = await _db.Promotions
                .Include(p => p.Targets)
                .ThenInclude(t => t.Product)
                .Include(p => p.Targets)
                .ThenInclude(t => t.Category)
                .Include(p => p.Targets)
                .ThenInclude(t => t.Brand)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (p == null) return null;

            return new PromotionDTO
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DiscountType = p.DiscountType,
                DiscountValue = p.DiscountValue,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                IsActive = p.IsActive,
                IsCurrentlyActive = p.IsActive && p.StartDate <= now && p.EndDate >= now,
                Targets = p.Targets.Select(t => new PromotionTargetDTO
                {
                    Id = t.Id,
                    ProductId = t.ProductId,
                    ProductName = t.Product != null ? t.Product.Name : null,
                    CategoryId = t.CategoryId,
                    CategoryName = t.Category != null ? t.Category.Name : null,
                    BrandId = t.BrandId,
                    BrandName = t.Brand != null ? t.Brand.Name : null
                }).ToList()
            };
        }

        public async Task<IEnumerable<PromotionDTO>> GetActiveAsync()
        {
            var now = DateTime.UtcNow;
            var all = await GetAllAsync();
            return all.Where(p => p.IsCurrentlyActive);
        }

        public async Task<PromotionDTO> CreateAsync(CreatePromotionDTO dto)
        {
            var promotion = new Promotion
            {
                Name = dto.Name,
                Description = dto.Description,
                DiscountType = dto.DiscountType,
                DiscountValue = dto.DiscountValue,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                IsActive = true,
                Targets = dto.Targets.Select(t => new PromotionTarget
                {
                    ProductId = t.ProductId,
                    CategoryId = t.CategoryId,
                    BrandId = t.BrandId
                }).ToList()
            };

            _db.Promotions.Add(promotion);
            await _db.SaveChangesAsync();

            return (await GetByIdAsync(promotion.Id))!;
        }

        public async Task<PromotionDTO?> UpdateAsync(int id, CreatePromotionDTO dto)
        {
            var promotion = await _db.Promotions
                .Include(p => p.Targets)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (promotion == null) return null;

            promotion.Name = dto.Name;
            promotion.Description = dto.Description;
            promotion.DiscountType = dto.DiscountType;
            promotion.DiscountValue = dto.DiscountValue;
            promotion.StartDate = dto.StartDate;
            promotion.EndDate = dto.EndDate;

            // Replace targets
            _db.PromotionTargets.RemoveRange(promotion.Targets);
            promotion.Targets = dto.Targets.Select(t => new PromotionTarget
            {
                ProductId = t.ProductId,
                CategoryId = t.CategoryId,
                BrandId = t.BrandId
            }).ToList();

            await _db.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var promotion = await _db.Promotions.FindAsync(id);
            if (promotion == null) return false;

            _db.Promotions.Remove(promotion);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<decimal> CalculateDiscountAsync(int productId, decimal unitPrice)
        {
            var promotion = await GetActivePromotionForProductAsync(productId);
            if (promotion == null) return 0;

            return promotion.DiscountType == DiscountType.Percentage
                ? Math.Round(unitPrice * (promotion.DiscountValue / 100), 2)
                : Math.Min(promotion.DiscountValue, unitPrice);
        }

        public async Task<string?> GetApplicablePromotionNameAsync(int productId)
        {
            var promotion = await GetActivePromotionForProductAsync(productId);
            return promotion?.Name;
        }

        private async Task<Promotion?> GetActivePromotionForProductAsync(int productId)
        {
            var now = DateTime.UtcNow;

            // Get the product with its category and brand
            var product = await _db.Products
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null) return null;

            // Find active promotions that target this product, its category or its brand
            var promotion = await _db.Promotions
                .Include(p => p.Targets)
                .Where(p =>
                    p.IsActive &&
                    p.StartDate <= now &&
                    p.EndDate >= now &&
                    p.Targets.Any(t =>
                        t.ProductId == productId ||
                        (t.CategoryId != null && t.CategoryId == product.CategoryId) ||
                        (t.BrandId != null && t.BrandId == product.BrandId)
                    )
                )
                .FirstOrDefaultAsync();

            return promotion;
        }
    }
}