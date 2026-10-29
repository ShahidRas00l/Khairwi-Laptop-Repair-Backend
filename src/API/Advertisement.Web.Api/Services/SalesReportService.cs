using Advertisement.Application.Features.Reports.Dto;
using Advertisement.Application.Models.Common;
using Advertisement.Infrastructure.Persistence;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Web.Api.Services;

public static class SalesReportService
{
    public static async Task<OperationResult<SingleDaySalesReportDto>> GetSingleDayReportAsync(DateTime date, ApplicationDbContext dbContext, int storeId = 0)
    {
        var orders = await dbContext.Orders
            .Where(o => o.CreatedTime.Date == date.Date && o.Status == 1 && o.StoreId == storeId && o.DeletedTime == null)
            .Include(o => o.Items)
            .ToListAsync();


        var walkIns = await dbContext.PaidOuts
             .Where(w => w.CreatedTime.Date == date.Date && w.StoreId == storeId && w.DeletedTime == null)
             .ToListAsync();

        var returns = await dbContext.Returns
            .Include(r => r.Items)
            .Where(r => r.CreatedTime.Date == date.Date && r.StoreId == storeId && r.DeletedTime == null)
            .ToListAsync();

        var items = orders
            .SelectMany(o => o.Items)
            .GroupBy(x => x.Name)
            .Select(g => new SingleDaySalesItemDto
            {
                Name = g.Key,
                Quantity = g.Sum(x => x.Quantity),
                TotalPrice = g.Sum(x => x.TotalPrice),
                Discount = g.Sum(x => x.Discount),
                TotalDiscount = g.Sum(x => x.TotalDiscount)
            }).ToList();


        var returnItems = returns
            .SelectMany(o => o.Items)
            .Select(g => new SingleDaySalesItemDto
            {
                Name = g.Name,
                Quantity = g.Quantity,
                TotalPrice = g.RefundAmount,
                FullReturned = g.FullReturned
            }).ToList();

        var paidOutItems = walkIns
            .Select(g => new SingleDayPaidOutItemDto
            {
                Description = g.Description,
                Amount = g.Amount
            }).ToList();

        var response = new SingleDaySalesReportDto
        {
            Date = date.Date,
            TotalCashOrdersCount = orders.Count(o => o.CashAmount > 0),
            TotalCardOrdersCount = orders.Count(o => o.CardAmount > 0),
            HybridOrdersCount = orders.Count(o => o.CashAmount > 0 && o.CardAmount > 0),
            TotalSales = orders.Sum(o => o.GrandTotal),
            CashSales = orders.Sum(o => o.CashAmount),
            CardSales = orders.Sum(o => o.CardAmount),
            PaidOut = walkIns.Sum(w => w.Amount),
            TotalRefundOut = returns.Sum(r => r.TotalRefundAmount),
            CashRefundAmount = returns.Sum(r => r.CashRefundAmount),
            CardRefundAmount = returns.Sum(r => r.CardRefundAmount),
            Items = items,
            ReturnedItems = returnItems,
            PaidOutItems = paidOutItems
        };

        response.ActualTotalSales = response.CardSales + response.CashSales;
        response.CashSales -= response.CashRefundAmount;
        response.CardSales -= response.CardRefundAmount;
        response.TotalSales = response.CashSales + response.CardSales;
        response.CashSales -= response.PaidOut;

        return OperationResult<SingleDaySalesReportDto>.SuccessResult(response);
    }

    public static async Task<OperationResult<SingleDaySalesReportDto>> GetDateRangeReportAsync(DateTime fromDate, DateTime toDate, ApplicationDbContext dbContext, List<int>? storeIds = null)
    {
        if (fromDate.Date > toDate.Date)
        {
            return OperationResult<SingleDaySalesReportDto>.FailureResult("From date cannot be greater than To date.");
        }

        var ordersQuery = dbContext.Orders
            .Where(o => o.CreatedTime.Date >= fromDate.Date && o.CreatedTime.Date <= toDate.Date && o.Status == 1 && o.DeletedTime == null)
            .Include(o => o.Items)
            .AsQueryable();

        var walkInsQuery = dbContext.PaidOuts
            .Where(w => w.CreatedTime.Date >= fromDate.Date && w.CreatedTime.Date <= toDate.Date && w.DeletedTime == null)
            .AsQueryable();

        var returnsQuery = dbContext.Returns
            .Include(r => r.Items)
            .Where(r => r.CreatedTime.Date >= fromDate.Date && r.CreatedTime.Date <= toDate.Date && r.DeletedTime == null)
            .AsQueryable();

        var expenseQuery = dbContext.Transactions
            .Where(e => e.CreatedTime.Date >= fromDate.Date && e.CreatedTime.Date <= toDate.Date && e.DeletedTime == null)
            .AsQueryable();

        if (storeIds is { Count: > 0 })
        {
            ordersQuery = ordersQuery.Where(o => storeIds.Contains(o.StoreId.Value));
            walkInsQuery = walkInsQuery.Where(w => storeIds.Contains(w.StoreId.Value));
            returnsQuery = returnsQuery.Where(r => storeIds.Contains(r.StoreId.Value));
            expenseQuery = expenseQuery.Where(e => storeIds.Contains(e.StoreId.Value));
        }

        var orders = await ordersQuery.ToListAsync();
        var walkIns = await walkInsQuery.ToListAsync();
        var returns = await returnsQuery.ToListAsync();
        var expenses = await expenseQuery.ToListAsync();

        var items = orders
            .SelectMany(o => o.Items)
            .GroupBy(x => x.Name)
            .Select(g => new SingleDaySalesItemDto
            {
                Name = g.Key,
                Quantity = g.Sum(x => x.Quantity),
                TotalPrice = g.Sum(x => x.TotalPrice),
                Discount = g.Sum(x => x.Discount),
                TotalDiscount = g.Sum(x => x.TotalDiscount)
            }).ToList();

        var returnItems = returns
            .SelectMany(o => o.Items)
            .Select(g => new SingleDaySalesItemDto
            {
                Name = g.Name,
                Quantity = g.Quantity,
                TotalPrice = g.RefundAmount,
                FullReturned = g.FullReturned
            }).ToList();

        var paidOutItems = walkIns
            .Select(g => new SingleDayPaidOutItemDto
            {
                Description = g.Description,
                Amount = g.Amount
            }).ToList();

        var totalExpenseAmount = expenses.Sum(e => e.Amount);

        var response = new SingleDaySalesReportDto
        {
            // StoreId = storeId ?? 0,
            // StoreName = storeId.HasValue ? $"Store {storeId.Value}" : "All Stores",
            //  StoreAddress = string.Empty,
            Date = fromDate.Date,
            TotalCashOrdersCount = orders.Count(o => o.CashAmount > 0),
            TotalCardOrdersCount = orders.Count(o => o.CardAmount > 0),
            HybridOrdersCount = orders.Count(o => o.CashAmount > 0 && o.CardAmount > 0),
            TotalSales = orders.Sum(o => o.GrandTotal),
            CashSales = orders.Sum(o => o.CashAmount),
            CardSales = orders.Sum(o => o.CardAmount),
            PaidOut = walkIns.Sum(w => w.Amount),
            TotalRefundOut = returns.Sum(r => r.TotalRefundAmount),
            CashRefundAmount = returns.Sum(r => r.CashRefundAmount),
            CardRefundAmount = returns.Sum(r => r.CardRefundAmount),
            Items = items,
            ReturnedItems = returnItems,
            PaidOutItems = paidOutItems,
            TotalExpenseAmount = totalExpenseAmount
        };

        response.ActualTotalSales = response.CardSales + response.CashSales;
        response.CashSales -= response.CashRefundAmount;
        response.CardSales -= response.CardRefundAmount;
        response.TotalSales = response.CashSales + response.CardSales;
        response.CashSales -= response.PaidOut;

        return OperationResult<SingleDaySalesReportDto>.SuccessResult(response);
    }

    public static async Task<OperationResult<MemoryStream>> GetDateRangeReportExcelAsync(DateTime fromDate, DateTime toDate, ApplicationDbContext dbContext, int storeId = 0)
    {
        if (fromDate.Date > toDate.Date)
        {
            return OperationResult<MemoryStream>.FailureResult("From date cannot be greater than To date.");
        }

        var orders = await dbContext.Orders
            .Where(o => o.CreatedTime.Date >= fromDate.Date && o.CreatedTime.Date <= toDate.Date && o.Status == 1 && o.StoreId == storeId && o.DeletedTime == null)
            .Include(o => o.Items)
            .ToListAsync();

        var walkIns = await dbContext.PaidOuts
            .Where(w => w.CreatedTime.Date >= fromDate.Date && w.CreatedTime.Date <= toDate.Date && w.StoreId == storeId && w.DeletedTime == null)
            .ToListAsync();

        var returns = await dbContext.Returns
            .Include(r => r.Items)
            .Where(r => r.CreatedTime.Date >= fromDate.Date && r.CreatedTime.Date <= toDate.Date && r.StoreId == storeId && r.DeletedTime == null)
            .ToListAsync();

        var items = orders
            .SelectMany(o => o.Items)
            .GroupBy(x => x.Name)
            .Select(g => new SingleDaySalesItemDto
            {
                Name = g.Key,
                Quantity = g.Sum(x => x.Quantity),
                TotalPrice = g.Sum(x => x.TotalPrice),
                Discount = g.Sum(x => x.Discount),
                TotalDiscount = g.Sum(x => x.TotalDiscount)
            }).ToList();

        var returnItems = returns
            .SelectMany(o => o.Items)
            .Select(g => new SingleDaySalesItemDto
            {
                Name = g.Name,
                Quantity = g.Quantity,
                TotalPrice = g.RefundAmount,
                FullReturned = g.FullReturned
            }).ToList();

        var paidOutItems = walkIns
            .Select(g => new SingleDayPaidOutItemDto
            {
                Description = g.Description,
                Amount = g.Amount
            }).ToList();

        var response = new SingleDaySalesReportDto
        {
            Date = fromDate.Date,
            TotalSales = orders.Sum(o => o.GrandTotal),
            CashSales = orders.Sum(o => o.CashAmount),
            CardSales = orders.Sum(o => o.CardAmount),
            PaidOut = walkIns.Sum(w => w.Amount),
            TotalRefundOut = returns.Sum(r => r.TotalRefundAmount),
            CashRefundAmount = returns.Sum(r => r.CashRefundAmount),
            CardRefundAmount = returns.Sum(r => r.CardRefundAmount),
            Items = items,
            ReturnedItems = returnItems,
            PaidOutItems = paidOutItems
        };

        response.ActualTotalSales = response.CardSales + response.CashSales;
        response.CashSales -= response.CashRefundAmount;
        response.CardSales -= response.CardRefundAmount;
        response.TotalSales = response.CashSales + response.CardSales;
        response.CashSales -= response.PaidOut;

        var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Sales Report");

        int row = 1;
        ws.Cell(row, 1).Value = "Sales Report";
        ws.Range(row, 1, row, 5).Merge();
        ws.Cell(row, 1).Style.Font.Bold = true;
        ws.Cell(row, 1).Style.Font.FontSize = 16;
        ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        row++;

        ws.Cell(row, 1).Value = "From";
        ws.Cell(row, 2).Value = fromDate.Date.ToString("yyyy-MM-dd");
        ws.Cell(row, 3).Value = "To";
        ws.Cell(row, 4).Value = toDate.Date.ToString("yyyy-MM-dd");
        ws.Range(row, 1, row, 4).Style.Font.Bold = true;
        row += 2;

        ws.Cell(row, 1).Value = "Summary";
        ws.Cell(row, 1).Style.Font.Bold = true;
        ws.Cell(row, 1).Style.Fill.BackgroundColor = XLColor.LightBlue;
        row++;

        void SummaryLine(string label, decimal value)
        {
            ws.Cell(row, 1).Value = label;
            ws.Cell(row, 2).Value = value;
            ws.Cell(row, 2).Style.NumberFormat.Format = "£#,##0.00";
            row++;
        }

        SummaryLine("Actual Total Sales", response.ActualTotalSales);
        SummaryLine("Total Sales", response.TotalSales);
        SummaryLine("Cash Sales", response.CashSales);
        SummaryLine("Card Sales", response.CardSales);
        SummaryLine("Paid Out", response.PaidOut);
        SummaryLine("Total Refund Out", response.TotalRefundOut);
        SummaryLine("Cash Refund Amount", response.CashRefundAmount);
        SummaryLine("Card Refund Amount", response.CardRefundAmount);

        row += 1;

        ws.Cell(row, 1).Value = "Sold Items";
        ws.Range(row, 1, row, 5).Style.Font.Bold = true;
        ws.Range(row, 1, row, 5).Style.Fill.BackgroundColor = XLColor.YellowProcess;
        row++;

        ws.Cell(row, 1).Value = "Name";
        ws.Cell(row, 2).Value = "Quantity";
        ws.Cell(row, 3).Value = "Total Price";
        ws.Cell(row, 4).Value = "Discount";
        ws.Cell(row, 5).Value = "Total Discount";
        ws.Range(row, 1, row, 5).Style.Font.Bold = true;
        ws.Range(row, 1, row, 5).Style.Fill.BackgroundColor = XLColor.LightGray;
        row++;

        foreach (var item in response.Items)
        {
            ws.Cell(row, 1).Value = item.Name;
            ws.Cell(row, 2).Value = item.Quantity;
            ws.Cell(row, 3).Value = item.TotalPrice;
            ws.Cell(row, 3).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(row, 4).Value = item.Discount;
            ws.Cell(row, 4).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(row, 5).Value = item.TotalDiscount;
            ws.Cell(row, 5).Style.NumberFormat.Format = "£#,##0.00";
            row++;
        }

        row += 1;

        ws.Cell(row, 1).Value = "Returned Items";
        ws.Range(row, 1, row, 4).Style.Font.Bold = true;
        ws.Range(row, 1, row, 4).Style.Fill.BackgroundColor = XLColor.Orange;
        row++;

        ws.Cell(row, 1).Value = "Name";
        ws.Cell(row, 2).Value = "Quantity";
        ws.Cell(row, 3).Value = "Refund Amount";
        ws.Cell(row, 4).Value = "Full Returned";
        ws.Range(row, 1, row, 4).Style.Font.Bold = true;
        ws.Range(row, 1, row, 4).Style.Fill.BackgroundColor = XLColor.LightGray;
        row++;

        foreach (var item in response.ReturnedItems)
        {
            ws.Cell(row, 1).Value = item.Name;
            ws.Cell(row, 2).Value = item.Quantity;
            ws.Cell(row, 3).Value = item.TotalPrice;
            ws.Cell(row, 3).Style.NumberFormat.Format = "£#,##0.00";
            ws.Cell(row, 4).Value = item.FullReturned ? "Yes" : "No";
            row++;
        }

        row += 1;

        ws.Cell(row, 1).Value = "Paid Out Items";
        ws.Range(row, 1, row, 2).Style.Font.Bold = true;
        ws.Range(row, 1, row, 2).Style.Fill.BackgroundColor = XLColor.Red;
        ws.Range(row, 1, row, 2).Style.Font.FontColor = XLColor.White;
        row++;

        ws.Cell(row, 1).Value = "Description";
        ws.Cell(row, 2).Value = "Amount";
        ws.Range(row, 1, row, 2).Style.Font.Bold = true;
        ws.Range(row, 1, row, 2).Style.Fill.BackgroundColor = XLColor.LightGray;
        row++;

        foreach (var item in response.PaidOutItems)
        {
            ws.Cell(row, 1).Value = item.Description;
            ws.Cell(row, 2).Value = item.Amount;
            ws.Cell(row, 2).Style.NumberFormat.Format = "£#,##0.00";
            row++;
        }

        ws.Columns().AdjustToContents();

        var stream = new MemoryStream();
        wb.SaveAs(stream);
        stream.Position = 0;

        return OperationResult<MemoryStream>.SuccessResult(stream);
    }

    public static async Task<OperationResult<DashboardReportDto>> GetDashboardReportAsync(ApplicationDbContext dbContext, int storeId = 0)
    {
        // CreatedTime is stored in UTC (ApplicationDbContext), so "today" must be UTC too
        var today = DateTime.UtcNow.Date;
        var orders = await dbContext.Orders
            .Where(o => o.CreatedTime.Date == today && o.StoreId == storeId && o.DeletedTime == null)
            .ToListAsync();

        var completedOrders = orders.Where(o => o.Status == 1).ToList();
        var walkIns = await dbContext.PaidOuts
            .Where(w => w.CreatedTime.Date == today && w.StoreId == storeId && w.DeletedTime == null)
            .ToListAsync();

        var returns = await dbContext.Returns
          .Where(r => r.CreatedTime.Date == today && r.StoreId == storeId && r.DeletedTime == null)
          .ToListAsync();

        var response = new DashboardReportDto
        {
            TotalOrders = orders.Count,
            CompletedOrders = completedOrders.Count(),
            VoidOrders = orders.Count(o => o.Status == 2),
            TotalCashOrdersCount = completedOrders.Count(o => o.CashAmount > 0),
            TotalCardOrdersCount = completedOrders.Count(o => o.CardAmount > 0),
            HybridOrdersCount = completedOrders.Count(o => o.CashAmount > 0 && o.CardAmount > 0),
            TotalSales = completedOrders.Sum(o => o.GrandTotal),
            CashSales = completedOrders.Sum(o => o.CashAmount),
            CardSales = completedOrders.Sum(o => o.CardAmount),
            TotalPaidOut = walkIns.Sum(w => w.Amount),
            TotalRefundOut = returns.Sum(r => r.TotalRefundAmount),
            CashRefundAmount = returns.Sum(r => r.CashRefundAmount),
            CardRefundAmount = returns.Sum(r => r.CardRefundAmount)
        };

        response.ActualTotalSales = response.CardSales + response.CashSales;
        response.CashSales -= response.CashRefundAmount;

        response.CardSales -= response.CardRefundAmount;
        response.TotalSales = response.CashSales + response.CardSales;
        response.CashSales -= response.TotalPaidOut;

        return OperationResult<DashboardReportDto>.SuccessResult(response);
    }

    public static async Task<OperationResult<List<SalesReportRowDto>>> GetWeeklySalesReportAsync(ApplicationDbContext dbContext, DateTime? weekStart = null, int storeId = 0)
    {
        // Default to current week (Monday-Sunday)
        var today = DateTime.Today;
        var startOfWeek = weekStart?.Date ?? today.AddDays(-(int)today.DayOfWeek + (int)DayOfWeek.Monday);
        var endOfWeek = startOfWeek.AddDays(6);
        var result = new List<SalesReportRowDto>();
        var orders = await dbContext.Orders.Where(o => o.CreatedTime >= startOfWeek && o.CreatedTime <= endOfWeek && o.StoreId == storeId && o.Status == 1).ToListAsync();
        for (var date = startOfWeek; date <= endOfWeek; date = date.AddDays(1))
        {
            var ordersList = orders
                .Where(o => o.CreatedTime.Date == date && o.DeletedTime == null)
                .ToList();

            result.Add(new SalesReportRowDto
            {
                Date = date,
                DayName = date.DayOfWeek.ToString(),
                TotalSales = ordersList.Sum(o => o.CashAmount + o.CardAmount),
            });
        }
        return OperationResult<List<SalesReportRowDto>>.SuccessResult(result);
    }

    public static async Task<OperationResult<List<SingleDaySalesReportDto>>> GetAllStoresSingleDayReportAsync(ApplicationDbContext dbContext, DateTime? date = null)
    {
        var reportDate = (date ?? DateTime.Today).Date;

        var stores = await dbContext.Stores
            .Where(s => s.DeletedTime == null)
            .Select(s => new { s.Id, s.Name, s.Address })
            .Distinct()
            .ToListAsync();

        var results = new List<SingleDaySalesReportDto>();

        foreach (var store in stores)
        {
            var orders = await dbContext.Orders
                .Where(o => o.CreatedTime.Date == reportDate && o.Status == 1 && o.StoreId == store.Id && o.DeletedTime == null)
                .Include(o => o.Items)
                .ToListAsync();

            var walkIns = await dbContext.PaidOuts
                .Where(w => w.CreatedTime.Date == reportDate && w.StoreId == store.Id && w.DeletedTime == null)
                .ToListAsync();

            var returns = await dbContext.Returns
                .Include(r => r.Items)
                .Where(r => r.CreatedTime.Date == reportDate && r.StoreId == store.Id && r.DeletedTime == null)
                .ToListAsync();

            var items = orders
                .SelectMany(o => o.Items)
                .GroupBy(x => x.Name)
                .Select(g => new SingleDaySalesItemDto
                {
                    Name = g.Key,
                    Quantity = g.Sum(x => x.Quantity),
                    TotalPrice = g.Sum(x => x.TotalPrice),
                    Discount = g.Sum(x => x.Discount),
                    TotalDiscount = g.Sum(x => x.TotalDiscount)
                }).ToList();

            var returnItems = returns
                .SelectMany(o => o.Items)
                .Select(g => new SingleDaySalesItemDto
                {
                    Name = g.Name,
                    Quantity = g.Quantity,
                    TotalPrice = g.RefundAmount,
                    FullReturned = g.FullReturned
                }).ToList();

            var paidOutItems = walkIns
                .Select(g => new SingleDayPaidOutItemDto
                {
                    Description = g.Description,
                    Amount = g.Amount
                }).ToList();

            var response = new SingleDaySalesReportDto
            {
                StoreId = store.Id,
                StoreName = store.Name,
                StoreAddress = store.Address,
                Date = reportDate,
                TotalCashOrdersCount = orders.Count(o => o.CashAmount > 0),
                TotalCardOrdersCount = orders.Count(o => o.CardAmount > 0),
                HybridOrdersCount = orders.Count(o => o.CashAmount > 0 && o.CardAmount > 0),
                TotalSales = orders.Sum(o => o.GrandTotal),
                CashSales = orders.Sum(o => o.CashAmount),
                CardSales = orders.Sum(o => o.CardAmount),
                PaidOut = walkIns.Sum(w => w.Amount),
                TotalRefundOut = returns.Sum(r => r.TotalRefundAmount),
                CashRefundAmount = returns.Sum(r => r.CashRefundAmount),
                CardRefundAmount = returns.Sum(r => r.CardRefundAmount),
                Items = items,
                ReturnedItems = returnItems,
                PaidOutItems = paidOutItems
            };

            response.ActualTotalSales = response.CardSales + response.CashSales;
            response.CashSales -= response.CashRefundAmount;

            response.CardSales -= response.CardRefundAmount;
            response.TotalSales = response.CashSales + response.CardSales;
            response.CashSales -= response.PaidOut;

            results.Add(response);
        }

        return OperationResult<List<SingleDaySalesReportDto>>.SuccessResult(results);
    }
}
