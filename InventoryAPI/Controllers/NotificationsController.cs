using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InventoryAPI.Services;
using InventoryAPI.DTOs;

namespace InventoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Staff")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _service;
        private readonly IPurchaseOrderService _purchaseOrderService;

        public NotificationsController(
            INotificationService service,
            IPurchaseOrderService purchaseOrderService)
        {
            _service = service;
            _purchaseOrderService = purchaseOrderService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("unread")]
        public async Task<IActionResult> GetUnread()
            => Ok(await _service.GetUnreadAsync());

        [HttpGet("count")]
        public async Task<IActionResult> GetCount()
            => Ok(new { count = await _service.GetUnreadCountAsync() });

        [HttpPut("{id}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var success = await _service.MarkAsReadAsync(id);
            return success ? NoContent() : NotFound();
        }

        [HttpPut("read-all")]
        public async Task<IActionResult> MarkAllAsRead()
        {
            await _service.MarkAllAsReadAsync();
            return NoContent();
        }

        // POST: api/notifications/{id}/restock
        // Creates a pre-filled PO from a low stock notification
        [HttpPost("{id}/restock")]
        public async Task<IActionResult> Restock(int id, [FromBody] QuickRestockDTO dto)
        {
            var result = await _service.RestockFromNotificationAsync(id, dto);
            if (result.Error != null) return BadRequest(result.Error);
            return Ok(new { message = $"Purchase order #{result.PurchaseOrderId} created!", purchaseOrderId = result.PurchaseOrderId });
        }
    }
}