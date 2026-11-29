using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly AppDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public RegistrationService(AppDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<(bool Success, string? Error)> RegisterCustomerAsync(CustomerRegisterDTO dto)
        {
            var existing = await _userManager.FindByEmailAsync(dto.Email);
            if (existing != null)
                return (false, "An account with this email already exists.");

            var user = new IdentityUser
            {
                UserName = dto.Email.Split('@')[0],
                Email = dto.Email
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return (false, string.Join(", ", result.Errors.Select(e => e.Description)));

            await _userManager.AddToRoleAsync(user, "Viewer");

            // Create customer record
            _db.Customers.Add(new Customer
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address
            });

            await _db.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> CreateStaffAsync(StaffCreateDTO dto)
        {
            var allowedRoles = new[] { "Admin", "Staff", "Viewer" };
            if (!allowedRoles.Contains(dto.Role))
                return (false, $"Invalid role. Allowed: {string.Join(", ", allowedRoles)}");

            var existing = await _userManager.FindByEmailAsync(dto.Email);
            if (existing != null)
                return (false, "An account with this email already exists.");

            var user = new IdentityUser
            {
                UserName = dto.Username,
                Email = dto.Email
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return (false, string.Join(", ", result.Errors.Select(e => e.Description)));

            await _userManager.AddToRoleAsync(user, dto.Role);
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> SubmitSupplierRequestAsync(SupplierRequestDTO dto)
        {
            // Check if already submitted
            var existing = await _db.SupplierRequests
                .AnyAsync(r => r.Email == dto.Email && r.Status == SupplierRequestStatus.Pending);
            if (existing)
                return (false, "A request with this email is already pending review.");

            _db.SupplierRequests.Add(new SupplierRequest
            {
                CompanyName = dto.CompanyName,
                ContactPerson = dto.ContactPerson,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                Message = dto.Message,
                Status = SupplierRequestStatus.Pending,
                CreatedAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();
            return (true, null);
        }

        public async Task<IEnumerable<SupplierRequestResponseDTO>> GetSupplierRequestsAsync()
        {
            return await _db.SupplierRequests
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new SupplierRequestResponseDTO
                {
                    Id = r.Id,
                    CompanyName = r.CompanyName,
                    ContactPerson = r.ContactPerson,
                    Email = r.Email,
                    Phone = r.Phone,
                    Address = r.Address,
                    Message = r.Message,
                    Status = r.Status.ToString(),
                    CreatedAt = r.CreatedAt,
                    ReviewedAt = r.ReviewedAt,
                    ReviewNotes = r.ReviewNotes
                })
                .ToListAsync();
        }

        public async Task<(bool Success, string? Error)> ReviewSupplierRequestAsync(
            int id, ReviewSupplierRequestDTO dto)
        {
            var request = await _db.SupplierRequests.FindAsync(id);
            if (request == null)
                return (false, "Request not found.");

            if (request.Status != SupplierRequestStatus.Pending)
                return (false, "This request has already been reviewed.");

            // Require a unique password before approving a supplier.
            if (dto.Approved && (string.IsNullOrWhiteSpace(dto.PortalPassword) || dto.PortalPassword.Length < 12))
                return (false, "A unique password of at least 12 characters is required.");

            // Keep the supplier record, portal account and approval together.
            await using var transaction = await _db.Database.BeginTransactionAsync();
            if (dto.Approved)
            {
                var user = new IdentityUser
                {
                    UserName = request.Email,
                    Email = request.Email
                };
                var result = await _userManager.CreateAsync(user, dto.PortalPassword!);
                if (!result.Succeeded)
                    return (false, string.Join(", ", result.Errors.Select(e => e.Description)));

                var roleResult = await _userManager.AddToRoleAsync(user, "Supplier");
                if (!roleResult.Succeeded)
                    return (false, string.Join(", ", roleResult.Errors.Select(e => e.Description)));

                _db.Suppliers.Add(new Supplier
                {
                    Name = request.CompanyName,
                    ContactPerson = request.ContactPerson,
                    Email = request.Email,
                    Phone = request.Phone,
                    Address = request.Address,
                    PortalUserId = user.Id
                });
            }

            request.Status = dto.Approved
                ? SupplierRequestStatus.Approved
                : SupplierRequestStatus.Rejected;
            request.ReviewedAt = DateTime.UtcNow;
            request.ReviewNotes = dto.ReviewNotes;
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, null);
        }

        public async Task<(bool Success, string? Error)> ChangePasswordAsync(
            string userId, ChangePasswordDTO dto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return (false, "User not found.");

            var result = await _userManager.ChangePasswordAsync(
                user, dto.CurrentPassword, dto.NewPassword);

            if (!result.Succeeded)
                return (false, string.Join(", ", result.Errors.Select(e => e.Description)));

            return (true, null);
        }

        public async Task<(bool Success, string? Error)> ForgotPasswordAsync(ForgotPasswordDTO dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return (true, null); // Don't reveal if email exists

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // In production this would send an email
            // For now we return the token directly for testing
            return (true, token);
        }

        public async Task<(bool Success, string? Error)> ResetPasswordAsync(ResetPasswordDTO dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return (false, "Invalid email or token.");

            var result = await _userManager.ResetPasswordAsync(
                user, dto.Token, dto.NewPassword);

            if (!result.Succeeded)
                return (false, string.Join(", ", result.Errors.Select(e => e.Description)));

            return (true, null);
        }
    }
}