using Microsoft.AspNetCore.Mvc;
using InventoryAPI.DTOs;
using InventoryAPI.Models;
using InventoryAPI.Services;
using Microsoft.AspNetCore.Authorization;
using ClosedXML.Excel;

namespace InventoryAPI.Controllers
{
    [Authorize(Roles = "Admin,Staff")]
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

        // GET: api/reports/stock-export
        [HttpGet("stock-export")]
        public async Task<IActionResult> ExportStock(CancellationToken ct)
        {
            var stockValue = await _reportService.GetStockValueAsync(ct);

            using var workbook = new ClosedXML.Excel.XLWorkbook();
            var sheet = workbook.Worksheets.Add("Stock Report");

            // Header row
            sheet.Cell(1, 1).Value = "Product";
            sheet.Cell(1, 2).Value = "Category";
            sheet.Cell(1, 3).Value = "Stock";
            sheet.Cell(1, 4).Value = "Unit Price";
            sheet.Cell(1, 5).Value = "Total Value";

            var headerRow = sheet.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#1a1a1a");
            headerRow.Style.Font.FontColor = ClosedXML.Excel.XLColor.White;

            // Data rows
            var row = 2;
            foreach (var item in stockValue)
            {
                sheet.Cell(row, 1).Value = item.ProductName;
                sheet.Cell(row, 2).Value = item.Category ?? "—";
                sheet.Cell(row, 3).Value = item.Stock;
                sheet.Cell(row, 4).Value = (double)item.Price;
                sheet.Cell(row, 5).Value = (double)item.TotalValue;

                if (row % 2 == 0)
                    sheet.Row(row).Style.Fill.BackgroundColor =
                        ClosedXML.Excel.XLColor.FromHtml("#f9f9f9");

                row++;
            }

            // Grand total row
            var grandTotal = stockValue.Sum(x => x.TotalValue);
            sheet.Cell(row, 4).Value = "Grand Total";
            sheet.Cell(row, 5).Value = (double)grandTotal;
            sheet.Row(row).Style.Font.Bold = true;

            // Auto-fit columns
            sheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"StockReport-{DateTime.UtcNow:yyyy-MM-dd}.xlsx"
            );
        }
    }
}