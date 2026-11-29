using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using InventoryAPI.DTOs;
using InventoryAPI.Services;
using Microsoft.AspNetCore.Authorization;

namespace InventoryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST: api/auth/register
        [Authorize(Roles = "Admin")]
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDTO>> Register([FromBody] RegisterDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (response, error) = await _authService.RegisterAsync(dto);
            if (error != null)
                return BadRequest(error);

            return Ok(response);
        }

        // POST: api/auth/login
        [EnableRateLimiting("account")]
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDTO>> Login([FromBody] LoginDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (response, error) = await _authService.LoginAsync(dto);
            if (error != null)
                return Unauthorized(error);

            return Ok(response);
        }
    }
}