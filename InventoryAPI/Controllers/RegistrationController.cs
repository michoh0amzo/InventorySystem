using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InventoryAPI.DTOs;
using InventoryAPI.Services;

namespace InventoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrationController : ControllerBase
    {
        private readonly IRegistrationService _service;

        public RegistrationController(IRegistrationService service)
        {
            _service = service;
        }

        // POST: api/registration/customer
        // Public — anyone can register as a customer
        [HttpPost("customer")]
        public async Task<IActionResult> RegisterCustomer([FromBody] CustomerRegisterDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var (success, error) = await _service.RegisterCustomerAsync(dto);
            if (!success) return BadRequest(error);
            return Ok(new { message = "Account created successfully. You can now log in." });
        }

        // POST: api/registration/staff
        // Admin only — create staff accounts
        [HttpPost("staff")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateStaff([FromBody] StaffCreateDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var (success, error) = await _service.CreateStaffAsync(dto);
            if (!success) return BadRequest(error);
            return Ok(new { message = $"Staff account created successfully." });
        }

        // POST: api/registration/supplier-request
        // Public — supplier submits a request
        [HttpPost("supplier-request")]
        public async Task<IActionResult> SubmitSupplierRequest([FromBody] SupplierRequestDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var (success, error) = await _service.SubmitSupplierRequestAsync(dto);
            if (!success) return BadRequest(error);
            return Ok(new { message = "Your request has been submitted. We will review it shortly." });
        }

        // GET: api/registration/supplier-requests
        // Admin only — view all supplier requests
        [HttpGet("supplier-requests")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetSupplierRequests()
            => Ok(await _service.GetSupplierRequestsAsync());

        // PUT: api/registration/supplier-requests/{id}/review
        // Admin only — approve or reject
        [HttpPut("supplier-requests/{id}/review")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ReviewSupplierRequest(
            int id, [FromBody] ReviewSupplierRequestDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var (success, error) = await _service.ReviewSupplierRequestAsync(id, dto);
            if (!success) return BadRequest(error);
            return Ok(new { message = dto.Approved ? "Supplier approved and portal account created." : "Request rejected." });
        }

        public record AdminResetDTO([Required, EmailAddress] string Email,
            [Required, MinLength(12)] string NewPassword,
            [Required] string CurrentAdminPassword);

        // Reset a staff or supplier password after verifying the administrator.
        [EnableRateLimiting("account")]
        [HttpPost("admin-reset-password")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminResetPassword(
            [FromBody] AdminResetDTO dto, [FromServices] UserManager<IdentityUser> users)
        {
            var admin = await users.GetUserAsync(User);
            if (admin == null || !await users.IsInRoleAsync(admin, "Admin") ||
                !await users.CheckPasswordAsync(admin, dto.CurrentAdminPassword))
                return Forbid();

            var target = await users.FindByEmailAsync(dto.Email.Trim());
            if (target == null) return NotFound("Account not found.");
            var roles = await users.GetRolesAsync(target);
            if (roles.Contains("Admin") || (!roles.Contains("Staff") && !roles.Contains("Supplier")))
                return BadRequest("Only staff and supplier accounts can be reset here.");

            var token = await users.GeneratePasswordResetTokenAsync(target);
            var result = await users.ResetPasswordAsync(target, token, dto.NewPassword);
            if (!result.Succeeded)
                return BadRequest(string.Join(", ", result.Errors.Select(e => e.Description)));
            return Ok(new { message = "Password reset successfully." });
        }

        // PUT: api/registration/change-password
        // Authenticated — change own password
        [HttpPut("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();
            var (success, error) = await _service.ChangePasswordAsync(userId, dto);
            if (!success) return BadRequest(error);
            return Ok(new { message = "Password changed successfully." });
        }

        // POST: api/registration/forgot-password
        // Public — request password reset token
        [HttpPost("forgot-password")]
        public IActionResult ForgotPassword([FromBody] ForgotPasswordDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            // Reset delivery must be configured before enabling this endpoint.
            return StatusCode(503, new { message = "Password reset is currently unavailable. Contact an administrator." });
        }

        // POST: api/registration/reset-password
        // Public — reset password using token
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var (success, error) = await _service.ResetPasswordAsync(dto);
            if (!success) return BadRequest(error);
            return Ok(new { message = "Password reset successfully. You can now log in." });
        }
    }
}