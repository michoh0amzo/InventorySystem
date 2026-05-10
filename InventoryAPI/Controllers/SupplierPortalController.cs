using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InventoryAPI.DTOs;
using InventoryAPI.Services;

namespace InventoryAPI.Controllers
{
    [ApiController]
    [Route("api/supplier-portal")]
    public class SupplierPortalController : ControllerBase
    {
        private readonly ISupplierPortalService _service;

        public SupplierPortalController(ISupplierPortalService service)
        {
            _service = service;
        }

        // POST: api/supplier-portal/register
        // Admin only — creates a portal account for a supplier
        [HttpPost("register")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Register([FromBody] SupplierPortalRegisterDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var (success, error) = await _service.RegisterSupplierAccountAsync(dto);
            if (!success) return BadRequest(error);

            return Ok(new { message = "Supplier portal account created successfully." });
        }

        // GET: api/supplier-portal/my-orders
        // Supplier only — returns their own POs
        [HttpGet("my-orders")]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> GetMyOrders()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var orders = await _service.GetMyPurchaseOrdersAsync(userId);
            return Ok(orders);
        }

        // PUT: api/supplier-portal/my-orders/{id}/confirm
        // Supplier only — confirm or reject a PO
        [HttpPut("my-orders/{id}/confirm")]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> ConfirmOrder(int id, [FromBody] SupplierConfirmDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var (success, error) = await _service.ConfirmPurchaseOrderAsync(id, userId, dto);
            if (!success) return BadRequest(error);

            return NoContent();
        }
    }
}