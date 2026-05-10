using Microsoft.AspNetCore.Mvc;
using InventoryAPI.DTOs;
using InventoryAPI.Models;
using InventoryAPI.Services;
using Microsoft.AspNetCore.Authorization;

namespace InventoryAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        // GET: api/reports/summary
        [HttpGet("summary")]
        public async Task<ActionResult<SummaryReportDTO>> GetSummary(CancellationToken ct)
            => Ok(await _reportService.GetSummaryAsync(ct));

        // GET: api/reports/top-products?top=10
        [HttpGet("top-products")]
        public async Task<ActionResult<IEnumerable<TopProductDTO>>> GetTopProducts(
            [FromQuery] int top = 10, CancellationToken ct = default)
            => Ok(await _reportService.GetTopProductsAsync(top, ct));

        // GET: api/reports/stock-value
        [HttpGet("stock-value")]
        public async Task<ActionResult<IEnumerable<StockValueDTO>>> GetStockValue(
            CancellationToken ct)
            => Ok(await _reportService.GetStockValueAsync(ct));

        // GET: api/reports/activity?count=20
        [HttpGet("activity")]
        public async Task<ActionResult<IEnumerable<StockMovement>>> GetActivity(
            [FromQuery] int count = 20, CancellationToken ct = default)
            => Ok(await _reportService.GetRecentActivityAsync(count, ct));
    }
}