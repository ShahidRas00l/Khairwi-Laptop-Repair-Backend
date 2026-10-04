using Advertisement.Infrastructure.Persistence;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Advertisement.Web.Api.Services;

public static class MonthlyCashReportExcelGenerator
{
    public static async Task<MemoryStream> GenerateMonthlyCashReportExcel(int year, IEnumerable<int> months, ApplicationDbContext dbContext, int storeId)
    {
        var wb = new XLWorkbook();

        // Get store name for header
        var store = await dbContext.Stores.FirstOrDefaultAsync(s => s.Id == storeId);
        var shopName = store?.Name ?? $"Store #{storeId}";

        var monthList = months.Distinct().OrderBy(m => m).ToList();
        if (!monthList.Any())
        {
            var empty = new MemoryStream();
            wb.SaveAs(empty);
            empty.Position = 0;
            return empty;
        }

        // Prefetch all records for the selected months in one go
        var overallStart = new DateTime(year, monthList.First(), 1);
        var overallEnd = new DateTime(year, monthList.Last(), DateTime.DaysInMonth(year, monthList.Last()));

        var orders = await dbContext.Orders
            .AsNoTracking()
            .Where(o => o.Status == 1 && o.StoreId == storeId && o.DeletedTime == null && o.CreatedTime.Date >= overallStart && o.CreatedTime.Date <= overallEnd && monthList.Contains(o.CreatedTime.Month))
            .ToListAsync();

        var paidOuts = await dbContext.PaidOuts
            .AsNoTracking()
            .Where(p => p.StoreId == storeId && p.DeletedTime == null && p.CreatedTime.Date >= overallStart && p.CreatedTime.Date <= overallEnd && monthList.Contains(p.CreatedTime.Month))
            .ToListAsync();

        var returns = await dbContext.Returns
            .AsNoTracking()
            .Where(r => r.StoreId == storeId && r.DeletedTime == null && r.CreatedTime.Date >= overallStart && r.CreatedTime.Date <= overallEnd && monthList.Contains(r.CreatedTime.Month))
            .ToListAsync();

        foreach (var month in monthList)
        {
            var monthAbbr = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(month);
            var monthAbbrLower = monthAbbr.ToLower(CultureInfo.CurrentCulture);
            var lastDay = new DateTime(year, month, 1).AddMonths(1).AddDays(-1);

            var ws = wb.Worksheets.Add($"{monthAbbr} {year}");

            int row = 1;

            // Title rows
            ws.Cell(row, 1).Value = shopName;
            ws.Range(row, 1, row, 5).Merge();
            ws.Cell(row, 1).Style.Font.Bold = true;
            ws.Cell(row, 1).Style.Font.FontSize = 16;
            ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            row++;

            ws.Cell(row, 1).Value = "Monthly Cash Report";
            ws.Range(row, 1, row, 5).Merge();
            ws.Cell(row, 1).Style.Font.Bold = true;
            ws.Cell(row, 1).Style.Font.FontSize = 14;
            ws.Cell(row, 1).Style.Fill.BackgroundColor = XLColor.LightBlue;
            ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            row++;

            // Info row
            ws.Cell(row, 1).Value = "monthly cash:";
            ws.Cell(row, 1).Style.Font.Bold = true;
            ws.Cell(row, 2).Value = monthAbbrLower; // e.g., "nov"
            ws.Cell(row, 4).Value = "month End date:";
            ws.Cell(row, 4).Style.Font.Bold = true;
            ws.Cell(row, 5).Value = lastDay.ToString("dd MMMM yyyy");
            row += 2;

            // Header row
            ws.Cell(row, 1).Value = "Days";
            ws.Cell(row, 2).Value = "Date";
            ws.Cell(row, 3).Value = "Cash sale";
            ws.Cell(row, 4).Value = "Description of Expenses and Paid amount";
            ws.Cell(row, 5).Value = "Amount";
            ws.Range(row, 1, row, 5).Style.Font.Bold = true;
            ws.Range(row, 1, row, 5).Style.Fill.BackgroundColor = XLColor.YellowProcess;
            ws.Range(row, 1, row, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            row++;

            int firstDataRow = row;
            int daysInMonth = DateTime.DaysInMonth(year, month);

            for (int day = 1; day <= daysInMonth; day++)
            {
                var date = new DateTime(year, month, day);

                var dayOrders = orders.Where(o => o.CreatedTime.Date == date).ToList();
                var dayPaidOuts = paidOuts.Where(p => p.CreatedTime.Date == date).ToList();
                var dayReturns = returns.Where(r => r.CreatedTime.Date == date).ToList();

                decimal cashSale = dayOrders.Sum(o => o.CashAmount);
                decimal paidOutAmount = dayPaidOuts.Sum(p => p.Amount);
                decimal refundAmount = dayReturns.Sum(r => r.CashRefundAmount);

                // Net cash sale after paid outs and refunds
                cashSale -= paidOutAmount;
                cashSale -= refundAmount;

                ws.Cell(row, 1).Value = date.ToString("dddd");
                ws.Cell(row, 2).Value = date;
                ws.Cell(row, 2).Style.DateFormat.Format = "d-MMM-yy"; // e.g., 1-Nov-25
                ws.Cell(row, 3).Value = cashSale;
                ws.Cell(row, 3).Style.NumberFormat.Format = "£#,##0.00";

                // Leave columns 4 and 5 empty for manual entry
                ws.Cell(row, 4).Value = string.Empty;
                ws.Cell(row, 5).Value = string.Empty;
                ws.Cell(row, 5).Style.NumberFormat.Format = "£#,##0.00";
                row++;
            }

            int lastDataRow = row - 1;
            row += 1;

            // Totals section
            ws.Cell(row, 4).Value = "Total cash";
            ws.Cell(row, 4).Style.Font.Bold = true;
            ws.Cell(row, 5).FormulaA1 = $"=SUM(C{firstDataRow}:C{lastDataRow})";
            ws.Cell(row, 5).Style.Font.Bold = true;
            ws.Cell(row, 5).Style.NumberFormat.Format = "£#,##0.00";
            ws.Range(row, 4, row, 5).Style.Fill.BackgroundColor = XLColor.YellowProcess;
            row++;

            ws.Cell(row, 4).Value = "Total Expenses";
            ws.Cell(row, 4).Style.Font.Bold = true;
            ws.Cell(row, 5).FormulaA1 = $"=SUM(E{firstDataRow}:E{lastDataRow})";
            ws.Cell(row, 5).Style.Font.Bold = true;
            ws.Cell(row, 5).Style.NumberFormat.Format = "£#,##0.00";
            ws.Range(row, 4, row, 5).Style.Fill.BackgroundColor = XLColor.YellowProcess;
            row++;

            ws.Cell(row, 4).Value = "Balance";
            ws.Cell(row, 4).Style.Font.Bold = true;
            // Balance = Total cash - Total Expenses (previous two rows)
            ws.Cell(row, 5).FormulaA1 = $"=E{row - 2}-E{row - 1}";
            ws.Cell(row, 5).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(row, 5).Style.Font.Bold = true;
            ws.Range(row, 4, row, 5).Style.Fill.BackgroundColor = XLColor.LightGray;
            row++;

            ws.Cell(row, 4).Value = "last week";
            ws.Cell(row, 4).Style.Font.Bold = true;
            ws.Cell(row, 5).Value = 0;
            ws.Cell(row, 5).Style.NumberFormat.Format = "£#,##0.00";
            row++;

            ws.Cell(row, 4).Value = "Total balance";
            ws.Cell(row, 4).Style.Font.Bold = true;
            ws.Cell(row, 4).Style.Font.FontColor = XLColor.Red;
            ws.Cell(row, 5).FormulaA1 = $"=E{row - 2}+E{row - 1}";
            ws.Cell(row, 5).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(row, 5).Style.Font.Bold = true;
            ws.Cell(row, 5).Style.Font.FontColor = XLColor.Red;
            ws.Range(row, 4, row, 5).Style.Fill.BackgroundColor = XLColor.LightGray;
            row += 2;

            ws.Cell(row, 4).Value = "Total After Paid out";
            ws.Cell(row, 4).Style.Font.Bold = true;
            ws.Cell(row, 5).FormulaA1 = $"=E{row - 6}";
            ws.Cell(row, 5).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(row, 5).Style.Font.Bold = true;
            ws.Range(row, 4, row, 5).Style.Fill.BackgroundColor = XLColor.LightGray;
            row++;

            ws.Cell(row, 4).Value = "Total after Expense";
            ws.Cell(row, 4).Style.Font.Bold = true;
            ws.Cell(row, 5).FormulaA1 = $"=E{row - 2}";
            ws.Cell(row, 5).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(row, 5).Style.Font.Bold = true;
            ws.Range(row, 4, row, 5).Style.Fill.BackgroundColor = XLColor.LightGray;
            row += 2;

            ws.Cell(row, 1).Value = "Note:";

            // Auto-size columns
            ws.Columns().AdjustToContents();
        }

        var stream = new MemoryStream();
        wb.SaveAs(stream);
        stream.Position = 0;
        return stream;
    }
}
