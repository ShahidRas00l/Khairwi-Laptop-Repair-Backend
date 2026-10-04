using Advertisement.Infrastructure.Persistence;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Web.Api.Services;

public static class ProductSalesExcelGenerator
{
    public static async Task<MemoryStream> GenerateAsync(DateTime fromDate, DateTime toDate, ApplicationDbContext dbContext, int storeId = 0)
    {
        var orders = await dbContext.Orders
            .Where(o => o.Status == 1
                        && o.DeletedTime == null
                        && o.CreatedTime.Date >= fromDate.Date
                        && o.CreatedTime.Date <= toDate.Date
                        && (storeId == 0 || o.StoreId == storeId))
            .Include(o => o.Items)
            .ToListAsync();

        var productSales = orders
            .SelectMany(o => o.Items)
            .GroupBy(i => new { i.Name, i.Color, i.ModelNumber })
            .Select(g => new
            {
                ProductName = g.Key.Name,
                g.Key.Color,
                g.Key.ModelNumber,
                QuantitySold = g.Sum(x => x.Quantity),
                TotalSales = g.Sum(x => x.TotalPrice)
            })
            .OrderByDescending(x => x.QuantitySold)
            .ToList();

        var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Products Sold");

        // === Title Row ===
        ws.Cell(1, 1).Value = $"Product Sales Report ({fromDate:dd MMM yyyy} - {toDate:dd MMM yyyy})";
        ws.Range(1, 1, 1, 5).Merge().Style
            .Font.SetBold()
            .Font.SetFontSize(14)
            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

        // Leave one blank line after title
        int startRow = 3;

        // === Header Row ===
        ws.Cell(startRow, 1).Value = "Product Name";
        ws.Cell(startRow, 2).Value = "Model";
        ws.Cell(startRow, 3).Value = "Color";
        ws.Cell(startRow, 4).Value = "Quantity Sold";
        ws.Cell(startRow, 5).Value = "Total Sales (£)";

        var headerRange = ws.Range(startRow, 1, startRow, 5);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        // === Data Rows ===
        for (int i = 0; i < productSales.Count; i++)
        {
            var p = productSales[i];
            int row = startRow + 1 + i;

            ws.Cell(row, 1).Value = p.ProductName;
            ws.Cell(row, 2).Value = p.ModelNumber;
            ws.Cell(row, 3).Value = p.Color;
            ws.Cell(row, 4).Value = p.QuantitySold;
            ws.Cell(row, 5).Value = p.TotalSales;
            ws.Cell(row, 5).Style.NumberFormat.Format = "£#,##0.00";
        }

        int totalRow = startRow + 1 + productSales.Count;

        // === Footer Totals ===
        ws.Cell(totalRow, 1).Value = "TOTAL";
        ws.Cell(totalRow, 1).Style.Font.Bold = true;

        ws.Cell(totalRow, 4).FormulaA1 = $"=SUM(D{startRow + 1}:D{totalRow - 1})";
        ws.Cell(totalRow, 4).Style.Font.Bold = true;

        ws.Cell(totalRow, 5).FormulaA1 = $"=SUM(E{startRow + 1}:E{totalRow - 1})";
        ws.Cell(totalRow, 5).Style.Font.Bold = true;
        ws.Cell(totalRow, 5).Style.NumberFormat.Format = "£#,##0.00";

        // === Borders ===
        var dataRange = ws.Range(startRow, 1, totalRow, 5);
        dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        // Auto-fit columns and align
        ws.Columns().AdjustToContents();
        ws.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        // === Footer Note ===
        ws.Cell(totalRow + 2, 1).Value = "Report generated automatically by Sell and Repair System.";
        ws.Range(totalRow + 2, 1, totalRow + 2, 5).Merge().Style
            .Font.SetItalic()
            .Font.SetFontColor(XLColor.Gray)
            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);

        var stream = new MemoryStream();
        wb.SaveAs(stream);
        stream.Position = 0;
        return stream;
    }
}
