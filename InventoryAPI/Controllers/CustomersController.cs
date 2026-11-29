using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryAPI.Models;
using InventoryAPI.Services;
using Microsoft.AspNetCore.Authorization;

namespace InventoryAPI.Controllers
{
    [Authorize(Roles = "Admin,Staff")]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Customer>>> GetCustomers(CancellationToken ct)
            => Ok(await _customerService.GetAllAsync(ct));

        [HttpGet("{id}")]
        public async Task<ActionResult<Customer>> GetCustomer(int id, CancellationToken ct)
        {
            var customer = await _customerService.GetByIdAsync(id, ct);
            return customer == null ? NotFound() : Ok(customer);
        }

        // GET: api/customers/5/orders
        [HttpGet("{id}/orders")]
        public async Task<ActionResult<IEnumerable<Order>>> GetCustomerOrders(int id, CancellationToken ct)
        {
            var customer = await _customerService.GetByIdAsync(id, ct);
            if (customer == null) return NotFound();

            var orders = await _customerService.GetOrdersAsync(id, ct);
            return Ok(orders);
        }

        [HttpPost]
        public async Task<ActionResult<Customer>> CreateCustomer(Customer customer, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _customerService.CreateAsync(customer, ct);
            return CreatedAtAction(nameof(GetCustomer), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer(int id, Customer customer, CancellationToken ct)
        {
            if (id != customer.Id)
                return BadRequest("ID mismatch");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _customerService.UpdateAsync(id, customer, ct);
            }
            catch (DbUpdateConcurrencyException)
            {
                var exists = await _customerService.GetByIdAsync(id, ct);
                return exists == null ? NotFound() : Conflict("Customer was modified by another request.");
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id, CancellationToken ct)
        {
            var deleted = await _customerService.DeleteAsync(id, ct);
            return deleted ? NoContent() : NotFound();
        }
    }
}