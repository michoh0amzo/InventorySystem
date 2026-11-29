using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryAPI.DTOs;
using InventoryAPI.Models;
using InventoryAPI.Services;
using Microsoft.AspNetCore.Authorization;

namespace InventoryAPI.Controllers
{
    [Authorize(Roles = "Admin,Staff")]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: api/products?search=iphone&categoryId=1&page=1&pageSize=20
        [HttpGet]
        public async Task<ActionResult<PagedResult<Product>>> GetProducts(
            [FromQuery] string? search,
            [FromQuery] int? categoryId,
            [FromQuery] int? supplierId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 20;

            return Ok(await _productService.GetAllAsync(
                search, categoryId, supplierId, page, pageSize, ct));
        }

        // GET: api/products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id, CancellationToken ct)
        {
            var product = await _productService.GetByIdAsync(id, ct);
            return product == null ? NotFound() : Ok(product);
        }

        // GET: api/products/low-stock
        [HttpGet("low-stock")]
        public async Task<ActionResult<IEnumerable<Product>>> GetLowStock(CancellationToken ct)
            => Ok(await _productService.GetLowStockAsync(ct));

        // GET: api/products/barcode/{code}
        [HttpGet("barcode/{code}")]
        public async Task<ActionResult<Product>> GetByBarcode(string code, CancellationToken ct)
        {
            var product = await _productService.GetByBarcodeAsync(code, ct);
            return product == null
                ? NotFound($"No product found with barcode '{code}'")
                : Ok(product);
        }

        // POST: api/products/barcode/register
        [Authorize(Roles = "Admin,Staff")]
        [HttpPost("barcode/register")]
        public async Task<ActionResult<Product>> RegisterByBarcode(
            [FromBody] BarcodeRegisterDTO dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (product, error) = await _productService.RegisterByBarcodeAsync(dto, ct);
            if (error != null)
                return BadRequest(error);

            return CreatedAtAction(nameof(GetProduct), new { id = product!.Id }, product);
        }

        // GET: api/products/barcode/{code}/check
        // Returns the product if found, or a 404 with a flag to trigger registration
        [HttpGet("barcode/{code}/check")]
        public async Task<IActionResult> CheckBarcode(string code, CancellationToken ct)
        {
            var product = await _productService.GetByBarcodeAsync(code, ct);

            if (product != null)
                return Ok(new { found = true, product });

            return Ok(new { found = false, barcode = code });
        }

        // POST: api/products
        [Authorize(Roles = "Admin,Staff")]
        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(
            Product product, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _productService.CreateAsync(product, ct);
            return CreatedAtAction(nameof(GetProduct), new { id = created.Id }, created);
        }

        // PUT: api/products/5
        [Authorize(Roles = "Admin,Staff")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(
            int id, Product product, CancellationToken ct)
        {
            if (id != product.Id)
                return BadRequest("ID mismatch");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _productService.UpdateAsync(id, product, ct);
            }
            catch (DbUpdateConcurrencyException)
            {
                var exists = await _productService.GetByIdAsync(id, ct);
                return exists == null
                    ? NotFound()
                    : Conflict("Product was modified by another request.");
            }

            return NoContent();
        }

        // DELETE: api/products/5
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id, CancellationToken ct)
        {
            var deleted = await _productService.DeleteAsync(id, ct);
            return deleted ? NoContent() : NotFound();
        }
    }
}