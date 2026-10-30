using Advertisement.Application.Features.Stores.Queries;
using Advertisement.Domain.Enums;
using Advertisement.Infrastructure.Persistence;
using Advertisement.Web.Api.Dtos;
using Advertisement.Web.Api.Services;
using Advertisement.WebFramework.BaseController;
using Advertisement.WebFramework.Filters;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[Authorize]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/Reports")]
public class ReportsController(ApplicationDbContext dbContext, ISender sender) : BaseController
{

    [RequirePermission(AppPermission.Reports)]
    [HttpGet("SalesExcel")]
    public async Task<IActionResult> GetSalesReportExcel([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, [FromQuery] int storeId)
    {
        var stream = await SalesReportExcelGenerator.GenerateAsync(fromDate, toDate, dbContext, storeId);
        var storeResult = await sender.Send(new GetStoreByIdQuery(storeId));
        var fileName = BuildExcelFileName(
            storeResult.IsSuccess ? storeResult.Result.Name : $"Store{storeId}",
            storeResult.IsSuccess ? storeResult.Result.Address : string.Empty,
            fromDate);

        return File(stream,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileName);
    }

    [RequirePermission(AppPermission.Reports)]
    [HttpGet("SoldItemsExcel")]
    public async Task<IActionResult> GetSalesReportExcelV2([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, [FromQuery] int storeId)
    {
        var result = await SalesReportService.GetDateRangeReportExcelAsync(fromDate, toDate, dbContext, storeId);

        if (!result.IsSuccess)
            return base.OperationResult(result);

        var storeResult = await sender.Send(new GetStoreByIdQuery(storeId));
        var fileName = BuildExcelFileName(
            storeResult.IsSuccess ? storeResult.Result.Name : $"Store{storeId}",
            storeResult.IsSuccess ? storeResult.Result.Address : string.Empty,
            fromDate);

        return File(result.Result,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileName);
    }

    [RequirePermission(AppPermission.Reports)]
    [HttpPost("CashSalesExcel")]
    public async Task<IActionResult> GetCashSalesReportExcel([FromBody] MonthlyCashReportRequestDto request)
    {
        var stream = await MonthlyCashReportExcelGenerator.GenerateMonthlyCashReportExcel(request.Year, request.Months, dbContext, request.StoreId);
        var storeResult = await sender.Send(new GetStoreByIdQuery(request.StoreId));

        var month = request.Months?.FirstOrDefault() ?? DateTime.Today.Month;
        var referenceDate = new DateTime(request.Year, month, 1);
        var fileName = BuildExcelFileName(
            storeResult.IsSuccess ? storeResult.Result.Name : $"Store{request.StoreId}",
            storeResult.IsSuccess ? storeResult.Result.Address : string.Empty,
            referenceDate);

        return File(stream,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileName);
    }

    [RequirePermission(AppPermission.Reports)]
    [HttpGet("SingleDaySales")]
    public async Task<IActionResult> GetSingleDaySales([FromQuery] DateTime? date, [FromQuery] int storeId)
    {
        var result = await SalesReportService.GetSingleDayReportAsync(date ?? DateTime.Today, dbContext, storeId);

        return base.OperationResult(result);
    }

    [RequirePermission(AppPermission.Reports)]
    [HttpGet("DateRangeSales")]
    public async Task<IActionResult> GetDateRangeSales([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, [FromQuery] List<int>? storeIds = null)
    {
        var result = await SalesReportService.GetDateRangeReportAsync(fromDate, toDate, dbContext, storeIds);

        return base.OperationResult(result);
    }

    [RequirePermission(AppPermission.Reports)]
    [HttpGet("AllStoresSingleDaySales")]
    public async Task<IActionResult> GetAllStoresSingleDaySales([FromQuery] DateTime? date)
    {
        var result = await SalesReportService.GetAllStoresSingleDayReportAsync(dbContext, date);

        return base.OperationResult(result);
    }

    [RequirePermission(AppPermission.Reports)]
    [HttpGet("WeeklySales")]
    public async Task<IActionResult> GetWeeklySales([FromQuery] DateTime? weekStart, [FromQuery] int storeId)
    {
        var result = await SalesReportService.GetWeeklySalesReportAsync(dbContext, weekStart, storeId);
        return base.OperationResult(result);
    }

    [RequirePermission(AppPermission.Dashboard, AppPermission.Reports)]
    [HttpGet("Dashboard")]
    public async Task<IActionResult> Dashboard([FromQuery] int storeId)
    {
        var result = await SalesReportService.GetDashboardReportAsync(dbContext, storeId);
        return base.OperationResult(result);
    }

    [RequirePermission(AppPermission.Reports)]
    [HttpGet("Purchases")]
    public async Task<IActionResult> GetPurchaseReport([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        var result = await PurchaseReportsService.GetPurchaseReportAsync(dbContext, fromDate, toDate);
        return base.OperationResult(result);
    }

    [RequirePermission(AppPermission.Reports)]
    [HttpGet("SoldItems/Export")]
    public async Task<IActionResult> GetProductsSoldExcel([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, [FromQuery] int storeId)
    {
        var stream = await ProductSalesExcelGenerator.GenerateAsync(fromDate, toDate, dbContext, storeId);
        var storeResult = await sender.Send(new GetStoreByIdQuery(storeId));
        var fileName = BuildExcelFileName(
            storeResult.IsSuccess ? storeResult.Result.Name : $"Store{storeId}",
            storeResult.IsSuccess ? storeResult.Result.Address : string.Empty,
            fromDate);

        return File(stream,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileName);
    }

    private static string BuildExcelFileName(string storeName, string storeAddress, DateTime referenceDate)
    {
        var monthName = referenceDate.ToString("MMMM");
        var year = referenceDate.ToString("yyyy");

        var safeStoreName = SanitizeFileNamePart(storeName);
        var safeStoreAddress = SanitizeFileNamePart(storeAddress);

        return $"{safeStoreName}_{safeStoreAddress}_{monthName}_{year}.xlsx";
    }

    private static string SanitizeFileNamePart(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "NA";

        var sanitized = value;
        foreach (var c in Path.GetInvalidFileNameChars())
        {
            sanitized = sanitized.Replace(c, '-');
        }

        return sanitized.Trim();
    }
}
