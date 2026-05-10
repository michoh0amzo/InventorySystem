using System.Security.Claims;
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
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var (success, token) = await _service.ForgotPasswordAsync(dto);
            // In production: send email. For now return token for testing
            return Ok(new { message = "If this email exists you will receive a reset token.", token });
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