using InventoryManagement.Api.DTOs;
using InventoryManagement.Api.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace InventoryManagement.Api.Services;

public class ExportService : IExportService
{
    public byte[] ExportToPdf(List<InventoryItemDto> items, int templateId)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return templateId switch
        {
            2 => GenerateGroupedTemplate(items),
            _ => GenerateTableTemplate(items)
        };
    }

    // Template 1: clean table layout, one row per item
    private static byte[] GenerateTableTemplate(List<InventoryItemDto> items)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Element(ComposeHeader);
                page.Content().Element(content =>
                {
                    content.PaddingTop(10).Column(col =>
                    {
                        col.Item().Text($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}")
                            .FontSize(8).FontColor(Colors.Grey.Medium);

                        col.Item().PaddingTop(10).Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.RelativeColumn(2);
                                cols.RelativeColumn(2);
                                cols.RelativeColumn(3);
                                cols.RelativeColumn(2);
                                cols.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                var headerStyle = TextStyle.Default.FontSize(9).Bold().FontColor(Colors.White);
                                void HeaderCell(string text) =>
                                    header.Cell().Background(Colors.BlueGrey.Darken3)
                                        .Padding(6).Text(text).Style(headerStyle);

                                HeaderCell("Type");
                                HeaderCell("ID");
                                HeaderCell("Comment");
                                HeaderCell("Assigned User");
                                HeaderCell("Purchase Date");
                            });

                            for (var i = 0; i < items.Count; i++)
                            {
                                var item = items[i];
                                var bg = i % 2 == 0 ? Colors.White : Colors.Grey.Lighten4;

                                void DataCell(string text) =>
                                    table.Cell().Background(bg).Padding(5).Text(text).FontSize(9);

                                DataCell(item.TypeLabel);
                                DataCell(item.Id.ToString()[..8].ToUpper());
                                DataCell(item.Comment);
                                DataCell(item.UserFullName ?? "—");
                                DataCell(item.PurchaseDate.ToString("yyyy-MM-dd"));
                            }
                        });
                    });
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Page ").FontSize(8).FontColor(Colors.Grey.Medium);
                    text.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Medium);
                    text.Span(" of ").FontSize(8).FontColor(Colors.Grey.Medium);
                    text.TotalPages().FontSize(8).FontColor(Colors.Grey.Medium);
                });
            });
        }).GeneratePdf();
    }

    // Template 2: grouped by user, card style
    private static byte[] GenerateGroupedTemplate(List<InventoryItemDto> items)
    {
        var grouped = items
            .GroupBy(i => i.UserFullName ?? "Unassigned")
            .OrderBy(g => g.Key)
            .ToList();

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(35);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Element(ComposeHeader);
                page.Content().Element(content =>
                {
                    content.PaddingTop(10).Column(col =>
                    {
                        col.Item().Text($"Inventory report grouped by user — {DateTime.Now:MMMM dd, yyyy}")
                            .FontSize(8).FontColor(Colors.Grey.Medium).Italic();

                        col.Item().PaddingTop(8).Text($"Total items: {items.Count}")
                            .FontSize(9).Bold();

                        foreach (var group in grouped)
                        {
                            col.Item().PaddingTop(14).Column(groupCol =>
                            {
                                groupCol.Item()
                                    .Background(Colors.Teal.Lighten4)
                                    .Padding(8)
                                    .Text(group.Key)
                                    .Bold()
                                    .FontSize(11);

                                foreach (var item in group)
                                {
                                    groupCol.Item()
                                        .BorderLeft(3).BorderColor(Colors.Teal.Medium)
                                        .PaddingLeft(10)
                                        .PaddingVertical(5)
                                        .Column(itemCol =>
                                        {
                                            itemCol.Item().Row(row =>
                                            {
                                                row.RelativeItem().Text(item.TypeLabel).Bold().FontSize(10);
                                                row.ConstantItem(120).AlignRight()
                                                    .Text(item.PurchaseDate.ToString("yyyy-MM-dd"))
                                                    .FontSize(9).FontColor(Colors.Grey.Darken1);
                                            });
                                            itemCol.Item().Text(item.Comment).FontSize(9).FontColor(Colors.Grey.Darken2);
                                            itemCol.Item().Text($"ID: {item.Id.ToString()[..8].ToUpper()}")
                                                .FontSize(8).FontColor(Colors.Grey.Medium);
                                        });
                                }
                            });
                        }
                    });
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Page ").FontSize(8).FontColor(Colors.Grey.Medium);
                    text.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Medium);
                    text.Span(" of ").FontSize(8).FontColor(Colors.Grey.Medium);
                    text.TotalPages().FontSize(8).FontColor(Colors.Grey.Medium);
                });
            });
        }).GeneratePdf();
    }

    private static void ComposeHeader(IContainer container)
    {
        container.BorderBottom(1).BorderColor(Colors.BlueGrey.Lighten2).PaddingBottom(8).Row(row =>
        {
            row.RelativeItem().Column(col =>
            {
                col.Item().Text("Inventory Report").Bold().FontSize(16);
                col.Item().Text("IDT Asset Management System").FontSize(9).FontColor(Colors.Grey.Medium);
            });
            row.ConstantItem(80).AlignRight().AlignMiddle()
                .Text("IDT").Bold().FontSize(22).FontColor(Colors.BlueGrey.Darken2);
        });
    }
}
