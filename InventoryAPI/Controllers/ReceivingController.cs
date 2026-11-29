using System.Data;
using System.Text.Json;
using System.Security.Claims;
using InventoryAPI.Data;
using InventoryAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryAPI.Controllers;

[ApiController]
[Authorize(Roles = "Admin,Staff")]
[Route("api/receiving")]
public class ReceivingController(AppDbContext db) : ControllerBase
{
    public record ScanRequest(string Code, bool Confirm = false);
    public record Line(string Barcode, int Quantity, string? Name = null,
        string? Sku = null, decimal? SellingPrice = null, string? Description = null,
        int? CategoryId = null, int? SupplierId = null, int? BrandId = null,
        int? DepartmentId = null);
    public record Receipt(int Version, string ReceiptId, List<Line> Items);
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    [HttpPost("scan")]
    public async Task<IActionResult> Scan(ScanRequest request, CancellationToken ct)
    {
        var code = request.Code?.Trim() ?? "";
        if (code.Length is 0 or > 20000) return BadRequest("Invalid scan length.");
        // Purchase order labels resolve against the current order in the database.
        if (code.StartsWith("INV-PO:", StringComparison.Ordinal))
        {
            if (!int.TryParse(code[7..], out var orderId) || orderId <= 0)
                return BadRequest("Invalid purchase order label.");
            return await ReceivePurchaseOrder(orderId, request.Confirm, ct);
        }

        Receipt? receipt;
        var structured = code.StartsWith('{');
        try
        {
            receipt = structured ? JsonSerializer.Deserialize<Receipt>(code, JsonOptions)
                : new Receipt(1, Guid.NewGuid().ToString("N"), [new Line(code, 1)]);
        }
        catch (JsonException) { return BadRequest("Invalid shipment QR format."); }

        if (receipt is null || receipt.Version != 1 ||
            string.IsNullOrWhiteSpace(receipt.ReceiptId) || receipt.ReceiptId.Length > 100 ||
            receipt.Items is null || receipt.Items.Count is 0 or > 100 ||
            receipt.Items.Any(x => x is null || string.IsNullOrWhiteSpace(x.Barcode) ||
                x.Barcode.Length > 100 || x.Quantity is <= 0 or > 1000000 ||
                x.Name?.Length > 200 || x.Sku?.Length > 100 || x.Description?.Length > 1000) ||
            receipt.Items.Select(x => x.Barcode).Distinct(StringComparer.Ordinal).Count() != receipt.Items.Count)
            return BadRequest("Invalid shipment fields or duplicate product lines.");

        var marker = "QR receipt: " + receipt.ReceiptId;
        // Serialize receiving operations and keep stock and movement records in one transaction.
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        if (structured && await db.StockMovements.AnyAsync(x => x.Reason == marker, ct))
            return Conflict("This shipment has already been received.");

        var preview = new List<object>();
        foreach (var line in receipt.Items)
        {
            var product = await db.Products.SingleOrDefaultAsync(x => x.Barcode == line.Barcode, ct);
            var isNew = product is null;
            if (product is null)
            {
                if (string.IsNullOrWhiteSpace(line.Name) || line.SellingPrice is null or <= 0)
                    return BadRequest($"Unknown barcode {line.Barcode}. Register the product or scan a complete QR label.");
                if (!string.IsNullOrWhiteSpace(line.Sku) && await db.Products.AnyAsync(x => x.SKU == line.Sku, ct))
                    return Conflict("SKU already belongs to another product.");
                if (line.CategoryId is int category && !await db.Categories.AnyAsync(x => x.Id == category, ct) ||
                    line.SupplierId is int supplier && !await db.Suppliers.AnyAsync(x => x.Id == supplier, ct) ||
                    line.BrandId is int brand && !await db.Brands.AnyAsync(x => x.Id == brand, ct) ||
                    line.DepartmentId is int department && !await db.Departments.AnyAsync(x => x.Id == department, ct))
                    return BadRequest("Unknown category, supplier, brand or department.");
                product = new Product { Barcode = line.Barcode, SKU = line.Sku, Name = line.Name,
                    Description = line.Description, Price = line.SellingPrice.Value, CategoryId = line.CategoryId,
                    SupplierId = line.SupplierId, BrandId = line.BrandId, DepartmentId = line.DepartmentId };
                if (request.Confirm) db.Products.Add(product);
            }
            if ((long)product.Stock + line.Quantity > int.MaxValue) return BadRequest("Stock limit exceeded.");
            preview.Add(new { product.Name, product.Barcode, product.SKU, product.Price,
                currentStock = product.Stock, quantity = line.Quantity,
                resultingStock = product.Stock + line.Quantity, isNew });
            if (!request.Confirm) continue;

            // Existing product details stay unchanged when stock is received.
            product.Stock += line.Quantity;
            db.StockMovements.Add(new StockMovement { Product = product, QuantityChanged = line.Quantity,
                Date = DateTime.UtcNow, Reason = structured ? marker : "Barcode receipt" });
        }
        if (!request.Confirm) return Ok(new { receipt.ReceiptId, items = preview, received = false });
        try
        {
            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        catch (DbUpdateException) { return Conflict("Stock changed or product data conflicts. Scan again."); }
        catch (Npgsql.PostgresException ex) when (ex.SqlState == "40001")
        { return Conflict("Concurrent stock update. Scan again."); }
        return Ok(new { receipt.ReceiptId, items = preview, received = true });
    }

    private async Task<IActionResult> ReceivePurchaseOrder(int id, bool confirm, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var order = await db.PurchaseOrders.Include(x => x.Items).ThenInclude(x => x.Product)
            .SingleOrDefaultAsync(x => x.Id == id, ct);
        if (order is null) return NotFound("Purchase order not found.");
        if (order.Status != PurchaseOrderStatus.Pending)
            return Conflict("Purchase order is already received or cancelled.");
        if (order.SupplierConfirmed != true)
            return BadRequest("Supplier must confirm the purchase order first.");
        if (order.Items.Count == 0) return BadRequest("Purchase order has no items.");

        // Combine repeated product lines before checking the final stock.
        var preview = new List<object>();
        foreach (var group in order.Items.GroupBy(x => x.ProductId))
        {
            var product = group.First().Product;
            var quantity = group.Sum(x => (long)x.Quantity);
            if (product is null || group.Any(x => x.Quantity <= 0) ||
                quantity <= 0 || quantity + product.Stock > int.MaxValue)
                return BadRequest("Invalid product or quantity in purchase order.");
            preview.Add(new { product.Name, barcode = product.Barcode ?? $"PO-{id}-{product.Id}",
                product.SKU, product.Price, currentStock = product.Stock, quantity,
                resultingStock = product.Stock + quantity, isNew = false });
            if (!confirm) continue;
            product.Stock += (int)quantity;
            db.StockMovements.Add(new StockMovement { ProductId = product.Id,
                QuantityChanged = (int)quantity, Date = DateTime.UtcNow,
                Reason = $"Purchase Order #{id} Received" });
        }

        if (!confirm) return Ok(new { receiptId = $"PO-{id}", items = preview, received = false });
        order.Status = PurchaseOrderStatus.Received;
        order.ReceivedDate = DateTime.UtcNow;
        try
        {
            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        catch (DbUpdateException) { return Conflict("Purchase order or stock changed. Scan again."); }
        catch (Npgsql.PostgresException ex) when (ex.SqlState == "40001")
        { return Conflict("Concurrent stock update. Scan again."); }
        return Ok(new { receiptId = $"PO-{id}", items = preview, received = true });
    }
}
