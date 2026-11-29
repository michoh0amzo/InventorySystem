using Microsoft.AspNetCore.Mvc;
using InventoryAPI.DTOs;
using InventoryAPI.Models;
using InventoryAPI.Services;
using Microsoft.AspNetCore.Authorization;

namespace InventoryAPI.Controllers
{
    [Authorize(Roles = "Admin,Staff")]
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseOrdersController : ControllerBase
    {
        private readonly IPurchaseOrderService _purchaseOrderService;

        public PurchaseOrdersController(IPurchaseOrderService purchaseOrderService)
        {
            _purchaseOrderService = purchaseOrderService;
        }

        // GET: api/purchaseorders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PurchaseOrder>>> GetAll(CancellationToken ct)
            => Ok(await _purchaseOrderService.GetAllAsync(ct));

        // GET: api/purchaseorders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PurchaseOrder>> GetById(int id, CancellationToken ct)
        {
            var po = await _purchaseOrderService.GetByIdAsync(id, ct);
            return po == null ? NotFound() : Ok(po);
        }

        // POST: api/purchaseorders
        [HttpPost]
        public async Task<ActionResult<PurchaseOrder>> Create(
            [FromBody] PurchaseOrderDTO dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (po, error) = await _purchaseOrderService.CreateAsync(dto, ct);
            if (error != null)
                return BadRequest(error);

            return CreatedAtAction(nameof(GetById), new { id = po!.Id }, po);
        }

        // PUT: api/purchaseorders/5/receive
        [HttpPut("{id}/receive")]
        public async Task<IActionResult> Receive(int id, CancellationToken ct)
        {
            var (success, error) = await _purchaseOrderService.ReceiveAsync(id, ct);
            if (!success)
                return error == "Purchase order not found." ? NotFound(error) : BadRequest(error);

            return NoContent();
        }

        // DELETE: api/purchaseorders/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct)
        {
            var (success, error) = await _purchaseOrderService.CancelAsync(id, ct);
            if (!success)
                return error == "Purchase order not found." ? NotFound(error) : BadRequest(error);

            return NoContent();
        }
    }
}