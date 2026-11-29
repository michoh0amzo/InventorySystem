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
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories(CancellationToken ct)
            => Ok(await _categoryService.GetAllAsync(ct));

        [HttpGet("{id}")]
        public async Task<ActionResult<Category>> GetCategory(int id, CancellationToken ct)
        {
            var category = await _categoryService.GetByIdAsync(id, ct);
            return category == null ? NotFound() : Ok(category);
        }

        [HttpPost]
        public async Task<ActionResult<Category>> CreateCategory(Category category, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _categoryService.CreateAsync(category, ct);
            return CreatedAtAction(nameof(GetCategory), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, Category category, CancellationToken ct)
        {
            if (id != category.Id)
                return BadRequest("ID mismatch");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _categoryService.UpdateAsync(id, category, ct);
            }
            catch (DbUpdateConcurrencyException)
            {
                var exists = await _categoryService.GetByIdAsync(id, ct);
                return exists == null ? NotFound() : Conflict("Category was modified by another request.");
            }

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id, CancellationToken ct)
        {
            var deleted = await _categoryService.DeleteAsync(id, ct);
            return deleted ? NoContent() : NotFound();
        }
    }
}