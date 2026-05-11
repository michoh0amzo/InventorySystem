using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using InventoryAPI.Models;

namespace InventoryAPI.Documents
{
    public class InvoiceDocument : IDocument
    {
        private readonly Order _order;
        private readonly string _storeName;

        public InvoiceDocument(Order order, string storeName = "Inventory Store")
        {
            _order = order;
            _storeName = storeName;
        }

        public DocumentMetadata GetMetadata() => new DocumentMetadata
        {
            Title = $"Invoice #{_order.Id}",
            Author = _storeName
        };

        public DocumentSettings GetSettings() => DocumentSettings.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeContent);
                page.Footer().Element(ComposeFooter);
            });
        }

        private void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text(_storeName)
                        .FontSize(22).Bold().FontColor("#1a1a1a");
                    col.Item().Text("Invoice")
                        .FontSize(14).FontColor("#888888");
                });

                row.ConstantItem(150).Column(col =>
                {
                    col.Item().AlignRight().Text($"Invoice #{_order.Id}")
                        .FontSize(14).Bold();
                    col.Item().AlignRight().Text($"Date: {_order.OrderDate:dd MMM yyyy}")
                        .FontColor("#888888");
                    col.Item().AlignRight().Text($"Status: {_order.Status}")
                        .FontColor(_order.Status == OrderStatus.Fulfilled ? "#16a34a" : "#888888");
                });
            });
        }

        private void ComposeContent(IContainer container)
        {
            container.Column(col =>
            {
                col.Spacing(20);

                // Customer info
                col.Item().BorderBottom(1).BorderColor("#ebebeb").PaddingBottom(12).Column(c =>
                {
                    c.Item().Text("Bill To").Bold().FontColor("#888888").FontSize(10);
                    c.Item().Text(
                        _order.Customer?.Name ?? _order.CustomerName ?? "Walk-in Customer"
                    ).Bold().FontSize(13);

                    if (_order.Customer?.Phone != null)
                        c.Item().Text(_order.Customer.Phone).FontColor("#555555");
                    if (_order.Customer?.Email != null)
                        c.Item().Text(_order.Customer.Email).FontColor("#555555");
                    if (_order.Customer?.Address != null)
                        c.Item().Text(_order.Customer.Address).FontColor("#555555");
                });

                // Items table
                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(cols =>
                    {
                        cols.RelativeColumn(4);
                        cols.RelativeColumn(1);
                        cols.RelativeColumn(2);
                        cols.RelativeColumn(1);
                        cols.RelativeColumn(2);
                    });

                    // Header
                    table.Header(header =>
                    {
                        header.Cell().Background("#1a1a1a").Padding(8)
                            .Text("Product").FontColor("#ffffff").Bold().FontSize(10);
                        header.Cell().Background("#1a1a1a").Padding(8)
                            .Text("Qty").FontColor("#ffffff").Bold().FontSize(10);
                        header.Cell().Background("#1a1a1a").Padding(8)
                            .Text("Unit Price").FontColor("#ffffff").Bold().FontSize(10);
                        header.Cell().Background("#1a1a1a").Padding(8)
                            .Text("Discount").FontColor("#ffffff").Bold().FontSize(10);
                        header.Cell().Background("#1a1a1a").Padding(8)
                            .Text("Subtotal").FontColor("#ffffff").Bold().FontSize(10);
                    });

                    // Rows
                    var rowIndex = 0;
                    foreach (var item in _order.OrderItems)
                    {
                        var bg = rowIndex % 2 == 0 ? "#ffffff" : "#f9f9f9";
                        var subtotal = item.Quantity * (item.UnitPrice - item.DiscountAmount);

                        table.Cell().Background(bg).Padding(8).Column(c =>
                        {
                            c.Item().Text(item.Product?.Name ?? $"Product #{item.ProductId}");
                            if (item.PromotionName != null)
                                c.Item().Text($"🎯 {item.PromotionName}")
                                    .FontSize(9).FontColor("#16a34a");
                            if (item.CustomPriceNote != null)
                                c.Item().Text($"💬 {item.CustomPriceNote}")
                                    .FontSize(9).FontColor("#2563eb");
                        });
                        table.Cell().Background(bg).Padding(8)
                            .Text(item.Quantity.ToString());
                        table.Cell().Background(bg).Padding(8)
                            .Text($"${item.UnitPrice:F2}");
                        table.Cell().Background(bg).Padding(8)
                            .Text(item.DiscountAmount > 0 ? $"-${item.DiscountAmount:F2}" : "—")
                            .FontColor(item.DiscountAmount > 0 ? "#16a34a" : "#888888");
                        table.Cell().Background(bg).Padding(8)
                            .Text($"${subtotal:F2}").Bold();

                        rowIndex++;
                    }
                });

                // Totals
                var total = _order.OrderItems.Sum(i =>
                    i.Quantity * (i.UnitPrice - i.DiscountAmount));
                var totalDiscount = _order.OrderItems.Sum(i =>
                    i.Quantity * i.DiscountAmount);
                var originalTotal = _order.OrderItems.Sum(i =>
                    i.Quantity * i.UnitPrice);

                col.Item().AlignRight().Column(c =>
                {
                    if (totalDiscount > 0)
                    {
                        c.Item().Text($"Subtotal: ${originalTotal:F2}").FontColor("#888888");
                        c.Item().Text($"Discount: -${totalDiscount:F2}").FontColor("#16a34a");
                    }
                    c.Item().PaddingTop(4).Text($"Total: ${total:F2}")
                        .FontSize(16).Bold();
                });

                // Notes
                if (_order.Status == OrderStatus.Fulfilled && _order.FulfilledDate.HasValue)
                {
                    col.Item().Background("#f0fdf4").Padding(10).Text(
                        $"Paid on {_order.FulfilledDate.Value:dd MMM yyyy}"
                    ).FontColor("#16a34a");
                }
            });
        }

        private void ComposeFooter(IContainer container)
        {
            container.BorderTop(1).BorderColor("#ebebeb").PaddingTop(8).Row(row =>
            {
                row.RelativeItem().Text(_storeName).FontColor("#888888").FontSize(9);
                row.RelativeItem().AlignCenter()
                    .Text("Thank you for your business!").FontColor("#888888").FontSize(9);
                row.RelativeItem().AlignRight()
                    .Text(text =>
                    {
                        text.Span("Page ").FontColor("#888888").FontSize(9);
                        text.CurrentPageNumber().FontColor("#888888").FontSize(9);
                        text.Span(" of ").FontColor("#888888").FontSize(9);
                        text.TotalPages().FontColor("#888888").FontSize(9);
                    });
            });
        }
    }
}