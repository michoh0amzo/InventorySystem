using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public class SupplierPortalService : ISupplierPortalService
    {
        private readonly AppDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public SupplierPortalService(AppDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<(bool Success, string? Error)> RegisterSupplierAccountAsync(
            SupplierPortalRegisterDTO dto)
        {
            // Check supplier exists
            var supplier = await _db.Suppliers.FindAsync(dto.SupplierId);
            if (supplier == null)
                return (false, $"Supplier ID {dto.SupplierId} not found.");

            // Check supplier doesn't already have a portal account
            if (!string.IsNullOrEmpty(supplier.PortalUserId))
                return (false, "This supplier already has a portal account.");

            // Check email not taken
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
                return (false, "A user with this email already exists.");

            // Create the Identity user
            var user = new IdentityUser
            {
                UserName = dto.Username,
                Email = dto.Email
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (false, errors);
            }

            // Assign Supplier role
            await _userManager.AddToRoleAsync(user, "Supplier");

            // Link user to supplier record
            supplier.PortalUserId = user.Id;
            await _db.SaveChangesAsync();

            return (true, null);
        }

        public async Task<IEnumerable<SupplierPurchaseOrderDTO>> GetMyPurchaseOrdersAsync(string userId)
        {
            // Find the supplier linked to this user
            var supplier = await _db.Suppliers
                .FirstOrDefaultAsync(s => s.PortalUserId == userId);

            if (supplier == null) return new List<SupplierPurchaseOrderDTO>();

            return await _db.PurchaseOrders
                .Include(po => po.Items)
                .ThenInclude(i => i.Product)
                .Where(po => po.SupplierId == supplier.Id)
                .OrderByDescending(po => po.OrderDate)
                .Select(po => new SupplierPurchaseOrderDTO
                {
                    Id = po.Id,
                    OrderDate = po.OrderDate,
                    Status = po.Status.ToString(),
                    Notes = po.Notes,
                    SupplierConfirmed = po.SupplierConfirmed,
                    SupplierConfirmedAt = po.SupplierConfirmedAt,
                    EstimatedDeliveryDate = po.EstimatedDeliveryDate,
                    SupplierNotes = po.SupplierNotes,
                    Items = po.Items.Select(i => new SupplierPurchaseOrderItemDTO
                    {
                        ProductId = i.ProductId,
                        ProductName = i.Product != null ? i.Product.Name : null,
                        Quantity = i.Quantity,
                        CostPrice = i.CostPrice
                    }).ToList()
                })
                .ToListAsync();
        }

        public async Task<(bool Success, string? Error)> ConfirmPurchaseOrderAsync(
            int poId, string userId, SupplierConfirmDTO dto)
        {
            // Find the supplier linked to this user
            var supplier = await _db.Suppliers
                .FirstOrDefaultAsync(s => s.PortalUserId == userId);

            if (supplier == null)
                return (false, "Supplier account not found.");

            // Find the PO and verify it belongs to this supplier
            var po = await _db.PurchaseOrders
                .FirstOrDefaultAsync(po => po.Id == poId && po.SupplierId == supplier.Id);

            if (po == null)
                return (false, "Purchase order not found.");

            if (po.Status != PurchaseOrderStatus.Pending)
                return (false, "Only pending purchase orders can be confirmed.");

            po.SupplierConfirmed = dto.Confirmed;
            po.SupplierConfirmedAt = DateTime.UtcNow;
            po.EstimatedDeliveryDate = dto.EstimatedDeliveryDate;
            po.SupplierNotes = dto.SupplierNotes;

            await _db.SaveChangesAsync();
            return (true, null);
        }
    }
}