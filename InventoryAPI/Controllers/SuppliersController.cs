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
    public class SuppliersController : ControllerBase
    {
        private readonly ISupplierService _supplierService;

        public SuppliersController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Supplier>>> GetSuppliers(CancellationToken ct)
            => Ok(await _supplierService.GetAllAsync(ct));

        [HttpGet("{id}")]
        public async Task<ActionResult<Supplier>> GetSupplier(int id, CancellationToken ct)
        {
            var supplier = await _supplierService.GetByIdAsync(id, ct);
            return supplier == null ? NotFound() : Ok(supplier);
        }

        [HttpPost]
        public async Task<ActionResult<Supplier>> CreateSupplier(Supplier supplier, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _supplierService.CreateAsync(supplier, ct);
            return CreatedAtAction(nameof(GetSupplier), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSupplier(int id, Supplier supplier, CancellationToken ct)
        {
            if (id != supplier.Id)
                return BadRequest("ID mismatch");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _supplierService.UpdateAsync(id, supplier, ct);
            }
            catch (DbUpdateConcurrencyException)
            {
                var exists = await _supplierService.GetByIdAsync(id, ct);
                return exists == null ? NotFound() : Conflict("Supplier was modified by another request.");
            }

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSupplier(int id, CancellationToken ct)
        {
            var deleted = await _supplierService.DeleteAsync(id, ct);
            return deleted ? NoContent() : NotFound();
        }
    }
}