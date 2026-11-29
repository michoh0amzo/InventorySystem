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
    public class ReturnsController : ControllerBase
    {
        private readonly IReturnService _returnService;

        public ReturnsController(IReturnService returnService)
        {
            _returnService = returnService;
        }

        // GET: api/returns
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Return>>> GetAll(CancellationToken ct)
            => Ok(await _returnService.GetAllAsync(ct));

        // GET: api/returns/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Return>> GetById(int id, CancellationToken ct)
        {
            var @return = await _returnService.GetByIdAsync(id, ct);
            return @return == null ? NotFound() : Ok(@return);
        }

        // POST: api/returns
        [HttpPost]
        public async Task<ActionResult<Return>> Create(
            [FromBody] ReturnDTO dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (@return, error) = await _returnService.CreateAsync(dto, ct);
            if (error != null)
                return BadRequest(error);

            return CreatedAtAction(nameof(GetById), new { id = @return!.Id }, @return);
        }
    }
}