using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<Product>> GetAllAsync(string? search, int? categoryId,
            int? supplierId, int page, int pageSize, CancellationToken ct)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .AsQueryable();

            // Match partial names and identifiers without case sensitivity.
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");
                var pattern = "%" + term + "%";
                query = query.Where(p =>
                    EF.Functions.ILike(p.Name, pattern, @"\") ||
                    (p.SKU != null && EF.Functions.ILike(p.SKU, pattern, @"\")) ||
                    (p.Barcode != null && EF.Functions.ILike(p.Barcode, pattern, @"\")));
            }

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (supplierId.HasValue)
                query = query.Where(p => p.SupplierId == supplierId.Value);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderBy(p => p.Name)
                .ThenBy(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PagedResult<Product>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<Product?> GetByIdAsync(int id, CancellationToken ct)
            => await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.Id == id, ct);

        public async Task<Product?> GetByBarcodeAsync(string barcode, CancellationToken ct)
            => await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.Barcode == barcode, ct);

        public async Task<IEnumerable<Product>> GetLowStockAsync(CancellationToken ct)
            => await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.Stock <= p.LowStockThreshold)
                .OrderBy(p => p.Stock)
                .ToListAsync(ct);

        public async Task<Product> CreateAsync(Product product, CancellationToken ct)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync(ct);
            return product;
        }

        public async Task<bool> UpdateAsync(int id, Product product, CancellationToken ct)
        {
            _context.Entry(product).State = EntityState.Modified;
            await _context.SaveChangesAsync(ct);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            var product = await _context.Products
                .FindAsync(new object[] { id }, ct);
            if (product == null) return false;
            _context.Products.Remove(product);
            await _context.SaveChangesAsync(ct);
            return true;
        }
        public async Task<(Product? Product, string? Error)> RegisterByBarcodeAsync(BarcodeRegisterDTO dto, CancellationToken ct)
        {
            // Check barcode not already taken
            var existing = await _context.Products
                .FirstOrDefaultAsync(p => p.Barcode == dto.Barcode, ct);
            if (existing != null)
                return (null, $"A product with barcode '{dto.Barcode}' already exists: {existing.Name}");

            // Check SKU not already taken if provided
            if (!string.IsNullOrWhiteSpace(dto.SKU))
            {
                var skuExists = await _context.Products
                    .AnyAsync(p => p.SKU == dto.SKU, ct);
                if (skuExists)
                    return (null, $"A product with SKU '{dto.SKU}' already exists.");
            }

            // Validate category if provided
            if (dto.CategoryId.HasValue)
            {
                var categoryExists = await _context.Categories
                    .AnyAsync(c => c.Id == dto.CategoryId.Value, ct);
                if (!categoryExists)
                    return (null, $"Category ID {dto.CategoryId} not found.");
            }

            // Validate supplier if provided
            if (dto.SupplierId.HasValue)
            {
                var supplierExists = await _context.Suppliers
                    .AnyAsync(s => s.Id == dto.SupplierId.Value, ct);
                if (!supplierExists)
                    return (null, $"Supplier ID {dto.SupplierId} not found.");
            }

            var product = new Product
            {
                Barcode = dto.Barcode,
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.InitialStock,
                LowStockThreshold = dto.LowStockThreshold,
                SKU = dto.SKU,
                CategoryId = dto.CategoryId,
                SupplierId = dto.SupplierId
            };

            _context.Products.Add(product);

            // Log initial stock movement if stock > 0
            if (dto.InitialStock > 0)
            {
                _context.StockMovements.Add(new StockMovement
                {
                    Product = product,
                    QuantityChanged = dto.InitialStock,
                    Date = DateTime.UtcNow,
                    Reason = "Initial Stock — Barcode Registration"
                });
            }

            await _context.SaveChangesAsync(ct);

            return (product, null);
        }
    }
}