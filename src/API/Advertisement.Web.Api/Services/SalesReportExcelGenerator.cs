using Advertisement.Application.Features.Reports.Dto;
using Advertisement.Infrastructure.Persistence;
using Azure;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Web.Api.Services;

public static class SalesReportExcelGenerator
{
    public static async Task<MemoryStream> GenerateAsync(DateTime fromDate, DateTime toDate, ApplicationDbContext dbContext, int storeId = 0)
    {
        var rows = new List<SalesReportRowDto>();

        var orders = await dbContext.Orders
            .Where(o => o.Status == 1 && o.CreatedTime.Date >= fromDate.Date && o.CreatedTime.Date <= toDate.Date && o.StoreId == storeId && o.DeletedTime == null)
            .ToListAsync();

        var walkIns = await dbContext.PaidOuts
            .Where(w => w.CreatedTime.Date >= fromDate.Date && w.CreatedTime.Date <= toDate.Date && w.StoreId == storeId && w.DeletedTime == null)
            .ToListAsync();

        var returns = await dbContext.Returns
            .Where(r => r.CreatedTime.Date >= fromDate.Date && r.CreatedTime.Date <= toDate.Date && r.StoreId == storeId && r.DeletedTime == null)
            .ToListAsync();

        for (var date = fromDate.Date; date <= toDate.Date; date = date.AddDays(1))
        {
            var orderList = orders
                .Where(o => o.CreatedTime.Date == date)
                .ToList();

            var walkInsList = walkIns
                .Where(w => w.CreatedTime.Date == date)
                .ToList();

            var returnsList = returns
                .Where(r => r.CreatedTime.Date == date)
                .ToList();

            var obj = new SalesReportRowDto
            {
                Date = date,
                DayName = date.DayOfWeek.ToString(),
                TotalSales = orderList.Sum(o => o.GrandTotal),
                CashSales = orderList.Sum(o => o.CashAmount),
                CardSales = orderList.Sum(o => o.CardAmount),
                PaidOut = walkInsList.Sum(w => w.Amount),
                RefundOut = returnsList.Sum(r => r.TotalRefundAmount),
                CashRefundAmount = returnsList.Sum(r => r.CashRefundAmount),
                CardRefundAmount = returnsList.Sum(r => r.CardRefundAmount),
                Description = string.Join(", ", walkInsList.Select(w => w.Description)),
                Expense = string.Empty,
                Amount = string.Empty
            };
            obj.ActualTotalSales = obj.CardSales + obj.CashSales;
            obj.CashSales -= obj.CashRefundAmount;
            obj.CardSales -= obj.CardRefundAmount;
            obj.TotalSales = obj.CashSales + obj.CardSales;
            obj.CashSales -= obj.PaidOut;
            rows.Add(obj);
        }

        var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Sales Report");
        ws.Cell(1, 1).Value = "Date";
        ws.Cell(1, 2).Value = "Day Name";
        ws.Cell(1, 3).Value = "Actual Total Sales";
        ws.Cell(1, 4).Value = "Total Sales";
        ws.Cell(1, 5).Value = "Cash Sales";
        ws.Cell(1, 6).Value = "Card Sales";
        ws.Cell(1, 7).Value = "Paid Out";
        ws.Cell(1, 8).Value = "Total Refund";
        ws.Cell(1, 9).Value = "Cash Refund";
        ws.Cell(1, 10).Value = "Card Refund";
        ws.Cell(1, 11).Value = "Description";
        ws.Cell(1, 12).Value = "Expense";
        ws.Cell(1, 13).Value = "Amount";

        // Style header row
        ws.Range(1, 1, 1, 13).Style.Font.Bold = true;
        ws.Range(1, 1, 1, 13).Style.Fill.BackgroundColor = XLColor.LightBlue;
        ws.Range(1, 1, 1, 13).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        for (int i = 0; i < rows.Count; i++)
        {
            var r = rows[i];
            ws.Cell(i + 2, 1).Value = r.Date.ToString("yyyy-MM-dd");
            ws.Cell(i + 2, 2).Value = r.DayName;
            ws.Cell(i + 2, 3).Value = r.ActualTotalSales;
            ws.Cell(i + 2, 3).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(i + 2, 4).Value = r.TotalSales;
            ws.Cell(i + 2, 4).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(i + 2, 5).Value = r.CashSales;
            ws.Cell(i + 2, 5).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(i + 2, 6).Value = r.CardSales;
            ws.Cell(i + 2, 6).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(i + 2, 7).Value = r.PaidOut;
            ws.Cell(i + 2, 7).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(i + 2, 8).Value = r.RefundOut;
            ws.Cell(i + 2, 8).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(i + 2, 9).Value = r.CashRefundAmount;
            ws.Cell(i + 2, 9).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(i + 2, 9).Style.Font.FontColor = XLColor.Red;
            ws.Cell(i + 2, 10).Value = r.CardRefundAmount;
            ws.Cell(i + 2, 10).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(i + 2, 10).Style.Font.FontColor = XLColor.Red;
            ws.Cell(i + 2, 11).Value = r.Description;
            ws.Cell(i + 2, 12).Value = r.Expense;
            ws.Cell(i + 2, 13).Value = r.Amount;
        }

        // Add gap after data rows
        int summaryRow = rows.Count + 4;
        ws.Cell(summaryRow, 2).Value = "TOTALS";
        ws.Cell(summaryRow, 2).Style.Font.Bold = true;
        ws.Cell(summaryRow, 2).Style.Fill.BackgroundColor = XLColor.Yellow;
        ws.Cell(summaryRow, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        // Add SUM formulas
        ws.Cell(summaryRow, 3).FormulaA1 =
            $"=SUM({ws.Cell(2, 3).Address}:{ws.Cell(rows.Count + 1, 3).Address})";
        ws.Cell(summaryRow, 4).FormulaA1 =
            $"=SUM({ws.Cell(2, 4).Address}:{ws.Cell(rows.Count + 1, 4).Address})";
        ws.Cell(summaryRow, 5).FormulaA1 =
            $"=SUM({ws.Cell(2, 5).Address}:{ws.Cell(rows.Count + 1, 5).Address})";
        ws.Cell(summaryRow, 6).FormulaA1 =
            $"=SUM({ws.Cell(2, 6).Address}:{ws.Cell(rows.Count + 1, 6).Address})";
        ws.Cell(summaryRow, 7).FormulaA1 =
            $"=SUM({ws.Cell(2, 7).Address}:{ws.Cell(rows.Count + 1, 7).Address})";
        ws.Cell(summaryRow, 8).FormulaA1 =
            $"=SUM({ws.Cell(2, 8).Address}:{ws.Cell(rows.Count + 1, 8).Address})";
        ws.Cell(summaryRow, 9).FormulaA1 =
            $"=SUM({ws.Cell(2, 9).Address}:{ws.Cell(rows.Count + 1, 9).Address})";
        ws.Cell(summaryRow, 10).FormulaA1 =
            $"=SUM({ws.Cell(2, 10).Address}:{ws.Cell(rows.Count + 1, 10).Address})";

        // Apply styles to the SUM cells
        for (int col = 3; col <= 10; col++)
        {
            ws.Cell(summaryRow, col).Style.Font.Bold = true;
            ws.Cell(summaryRow, col).Style.Fill.BackgroundColor = XLColor.Yellow;
            ws.Cell(summaryRow, col).Style.NumberFormat.Format = "£#,##0.00";
        }

        // Add additional calculated rows below totals - organized as separate boxes
        int detailsStartRow = summaryRow + 2;
        
        // ===== BOX 1: ACTUAL TOTAL SALES SECTION =====
        // Header: Total Actual Sales
        ws.Cell(detailsStartRow, 2).Value = "Total Actual Sales";
        ws.Cell(detailsStartRow, 2).Style.Font.Bold = true;
        ws.Cell(detailsStartRow, 2).Style.Font.FontSize = 14;
        ws.Cell(detailsStartRow, 2).Style.Fill.BackgroundColor = XLColor.FromArgb(70, 130, 180); // Steel Blue
        ws.Cell(detailsStartRow, 2).Style.Font.FontColor = XLColor.White;
        ws.Cell(detailsStartRow, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Cell(detailsStartRow, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thick;
        
        ws.Cell(detailsStartRow, 3).FormulaA1 = $"={ws.Cell(summaryRow, 3).Address}";
        ws.Cell(detailsStartRow, 3).Style.Font.Bold = true;
        ws.Cell(detailsStartRow, 3).Style.Font.FontSize = 14;
        ws.Cell(detailsStartRow, 3).Style.Fill.BackgroundColor = XLColor.FromArgb(70, 130, 180); // Steel Blue
        ws.Cell(detailsStartRow, 3).Style.Font.FontColor = XLColor.White;
        ws.Cell(detailsStartRow, 3).Style.NumberFormat.Format = "£#,##0.00";
        ws.Cell(detailsStartRow, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thick;

        // After Paid Out
        ws.Cell(detailsStartRow + 1, 2).Value = "After Paid Out";
        ws.Cell(detailsStartRow + 1, 2).Style.Font.Bold = true;
        ws.Cell(detailsStartRow + 1, 2).Style.Font.FontSize = 12;
        ws.Cell(detailsStartRow + 1, 2).Style.Fill.BackgroundColor = XLColor.FromArgb(144, 238, 144); // Light Green
        ws.Cell(detailsStartRow + 1, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Cell(detailsStartRow + 1, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Medium;
        
        ws.Cell(detailsStartRow + 1, 3).FormulaA1 = $"={ws.Cell(summaryRow, 3).Address}-{ws.Cell(summaryRow, 7).Address}";
        ws.Cell(detailsStartRow + 1, 3).Style.Font.Bold = true;
        ws.Cell(detailsStartRow + 1, 3).Style.Font.FontSize = 12;
        ws.Cell(detailsStartRow + 1, 3).Style.Fill.BackgroundColor = XLColor.FromArgb(144, 238, 144); // Light Green
        ws.Cell(detailsStartRow + 1, 3).Style.NumberFormat.Format = "£#,##0.00";
        ws.Cell(detailsStartRow + 1, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Medium;

        // After Expense
        ws.Cell(detailsStartRow + 2, 2).Value = "After Expense";
        ws.Cell(detailsStartRow + 2, 2).Style.Font.Bold = true;
        ws.Cell(detailsStartRow + 2, 2).Style.Font.FontSize = 12;
        ws.Cell(detailsStartRow + 2, 2).Style.Fill.BackgroundColor = XLColor.FromArgb(255, 215, 0); // Gold
        ws.Cell(detailsStartRow + 2, 2).Style.Font.FontColor = XLColor.DarkRed;
        ws.Cell(detailsStartRow + 2, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Cell(detailsStartRow + 2, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Medium;
        
        ws.Cell(detailsStartRow + 2, 3).FormulaA1 = $"={ws.Cell(detailsStartRow + 1, 3).Address}-SUM({ws.Cell(2, 13).Address}:{ws.Cell(rows.Count + 1, 13).Address})";
        ws.Cell(detailsStartRow + 2, 3).Style.Font.Bold = true;
        ws.Cell(detailsStartRow + 2, 3).Style.Font.FontSize = 12;
        ws.Cell(detailsStartRow + 2, 3).Style.Fill.BackgroundColor = XLColor.FromArgb(255, 215, 0); // Gold
        ws.Cell(detailsStartRow + 2, 3).Style.Font.FontColor = XLColor.DarkRed;
        ws.Cell(detailsStartRow + 2, 3).Style.NumberFormat.Format = "£#,##0.00";
        ws.Cell(detailsStartRow + 2, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Medium;

        // Gap between boxes
        int secondBoxStartRow = detailsStartRow + 4;

        // ===== BOX 2: TOTAL SALES SECTION =====
        // Header: Total Sales
        ws.Cell(secondBoxStartRow, 2).Value = "Total Sales";
        ws.Cell(secondBoxStartRow, 2).Style.Font.Bold = true;
        ws.Cell(secondBoxStartRow, 2).Style.Font.FontSize = 14;
        ws.Cell(secondBoxStartRow, 2).Style.Fill.BackgroundColor = XLColor.FromArgb(70, 130, 180); // Steel Blue
        ws.Cell(secondBoxStartRow, 2).Style.Font.FontColor = XLColor.White;
        ws.Cell(secondBoxStartRow, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Cell(secondBoxStartRow, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thick;
        
        ws.Cell(secondBoxStartRow, 3).FormulaA1 = $"={ws.Cell(summaryRow, 4).Address}";
        ws.Cell(secondBoxStartRow, 3).Style.Font.Bold = true;
        ws.Cell(secondBoxStartRow, 3).Style.Font.FontSize = 14;
        ws.Cell(secondBoxStartRow, 3).Style.Fill.BackgroundColor = XLColor.FromArgb(70, 130, 180); // Steel Blue
        ws.Cell(secondBoxStartRow, 3).Style.Font.FontColor = XLColor.White;
        ws.Cell(secondBoxStartRow, 3).Style.NumberFormat.Format = "£#,##0.00";
        ws.Cell(secondBoxStartRow, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thick;

        // After Paid Out
        ws.Cell(secondBoxStartRow + 1, 2).Value = "After Paid Out";
        ws.Cell(secondBoxStartRow + 1, 2).Style.Font.Bold = true;
        ws.Cell(secondBoxStartRow + 1, 2).Style.Font.FontSize = 12;
        ws.Cell(secondBoxStartRow + 1, 2).Style.Fill.BackgroundColor = XLColor.FromArgb(144, 238, 144); // Light Green
        ws.Cell(secondBoxStartRow + 1, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Cell(secondBoxStartRow + 1, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Medium;
        
        ws.Cell(secondBoxStartRow + 1, 3).FormulaA1 = $"={ws.Cell(summaryRow, 4).Address}-{ws.Cell(summaryRow, 7).Address}";
        ws.Cell(secondBoxStartRow + 1, 3).Style.Font.Bold = true;
        ws.Cell(secondBoxStartRow + 1, 3).Style.Font.FontSize = 12;
        ws.Cell(secondBoxStartRow + 1, 3).Style.Fill.BackgroundColor = XLColor.FromArgb(144, 238, 144); // Light Green
        ws.Cell(secondBoxStartRow + 1, 3).Style.NumberFormat.Format = "£#,##0.00";
        ws.Cell(secondBoxStartRow + 1, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Medium;

        // After Expense
        ws.Cell(secondBoxStartRow + 2, 2).Value = "After Expense";
        ws.Cell(secondBoxStartRow + 2, 2).Style.Font.Bold = true;
        ws.Cell(secondBoxStartRow + 2, 2).Style.Font.FontSize = 12;
        ws.Cell(secondBoxStartRow + 2, 2).Style.Fill.BackgroundColor = XLColor.FromArgb(255, 215, 0); // Gold
        ws.Cell(secondBoxStartRow + 2, 2).Style.Font.FontColor = XLColor.DarkRed;
        ws.Cell(secondBoxStartRow + 2, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Cell(secondBoxStartRow + 2, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Medium;
        
        ws.Cell(secondBoxStartRow + 2, 3).FormulaA1 = $"={ws.Cell(secondBoxStartRow + 1, 3).Address}-SUM({ws.Cell(2, 13).Address}:{ws.Cell(rows.Count + 1, 13).Address})";
        ws.Cell(secondBoxStartRow + 2, 3).Style.Font.Bold = true;
        ws.Cell(secondBoxStartRow + 2, 3).Style.Font.FontSize = 12;
        ws.Cell(secondBoxStartRow + 2, 3).Style.Fill.BackgroundColor = XLColor.FromArgb(255, 215, 0); // Gold
        ws.Cell(secondBoxStartRow + 2, 3).Style.Font.FontColor = XLColor.DarkRed;
        ws.Cell(secondBoxStartRow + 2, 3).Style.NumberFormat.Format = "£#,##0.00";
        ws.Cell(secondBoxStartRow + 2, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Medium;

        // Optionally, autofit columns
        ws.Columns().AdjustToContents();

        var stream = new MemoryStream();
        wb.SaveAs(stream);
        stream.Position = 0;
        return stream;
    }
}
