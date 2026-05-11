using InventoryAPI.Documents;
using InventoryAPI.DTOs;
using InventoryAPI.Models;
using InventoryAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Infrastructure;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using InventoryAPI.Documents;

namespace InventoryAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // GET: api/orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders(CancellationToken ct)
            => Ok(await _orderService.GetAllAsync(ct));

        // GET: api/orders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id, CancellationToken ct)
        {
            var order = await _orderService.GetByIdAsync(id, ct);
            return order == null ? NotFound() : Ok(order);
        }

        // POST: api/orders
        [HttpPost]
        public async Task<ActionResult<Order>> CreateOrder([FromBody] OrderDTO dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (order, error) = await _orderService.CreateAsync(dto, ct);
            if (error != null)
                return BadRequest(error);

            return CreatedAtAction(nameof(GetOrder), new { id = order!.Id }, order);
        }

        // PUT: api/orders/5/fulfil
        [HttpPut("{id}/fulfil")]
        public async Task<IActionResult> FulfilOrder(int id, CancellationToken ct)
        {
            var (success, error) = await _orderService.FulfilAsync(id, ct);
            if (!success)
                return error == "Order not found." ? NotFound(error) : BadRequest(error);

            return NoContent();
        }

        // DELETE: api/orders/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelOrder(int id, CancellationToken ct)
        {
            var (success, error) = await _orderService.CancelAsync(id, ct);
            if (!success)
                return error == "Order not found." ? NotFound(error) : BadRequest(error);

            return NoContent();
        }

        // GET: api/orders/stock-movements?productId=1
        [HttpGet("stock-movements")]
        public async Task<ActionResult<IEnumerable<StockMovement>>> GetStockMovements(
            [FromQuery] int? productId, CancellationToken ct)
            => Ok(await _orderService.GetStockMovementsAsync(productId, ct));

        // GET: api/orders/5/invoice
        [HttpGet("{id}/invoice")]
        public async Task<IActionResult> GetInvoice(int id, CancellationToken ct)
        {
            var order = await _orderService.GetByIdAsync(id, ct);
            if (order == null) return NotFound();

            QuestPDF.Settings.License = LicenseType.Community;

            var document = new InvoiceDocument(order);
            var pdf = document.GeneratePdf();

            return File(pdf, "application/pdf", $"Invoice-{id}.pdf");
        }
    }
}