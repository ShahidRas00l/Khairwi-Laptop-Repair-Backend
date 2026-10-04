using Advertisement.Application.Features.Reports.Dto;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Advertisement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Web.Api.Services;

public static class PurchaseReportsService
{
    public static async Task<OperationResult<List<PurchaseReportDto>>> GetPurchaseReportAsync(
        ApplicationDbContext dbContext,
        DateTime? fromDate = null,
        DateTime? toDate = null)
    {
        var from = (fromDate ?? DateTime.Today).Date;
        var to = (toDate ?? DateTime.Today).Date;
        var stores = await dbContext.Stores
            .Where(s => s.DeletedTime == null)
            .Select(s => new { s.Id, s.Name, s.Address })
            .ToListAsync();

        var purchases = await dbContext.WalkInPurchases
            .Where(p => p.CreatedTime.Date >= from && p.CreatedTime.Date <= to && p.DeletedTime == null)
            .ToListAsync();

        var results = stores.Select(store =>
        {
            var storePurchases = purchases.Where(p => p.StoreId == store.Id).ToList();

            return new PurchaseReportDto
            {
                StoreId = store.Id,
                StoreName = store.Name,
                StoreAddress = store.Address,
                FromDate = from,
                ToDate = to,
                TotalPurchasesCount = storePurchases.Count,
                TotalPurchasesAmount = storePurchases.Sum(p => p.AmountPaid),
                PendingPurchasesCount = storePurchases.Count(p => p.Status == PurchaseStatus.Pending),
                PendingPurchasesAmount = storePurchases.Where(p => p.Status == PurchaseStatus.Pending).Sum(p => p.AmountPaid),
                BankTransferPurchasesCount = storePurchases.Count(p => p.Status == PurchaseStatus.BankTransfered),
                BankTransferPurchasesAmount = storePurchases.Where(p => p.Status == PurchaseStatus.BankTransfered).Sum(p => p.AmountPaid),
                CompletedPurchasesCount = storePurchases.Count(p => p.Status == PurchaseStatus.Completed),
                CompletedPurchasesAmount = storePurchases.Where(p => p.Status == PurchaseStatus.Completed).Sum(p => p.AmountPaid),
                PartiallyCompletedPurchasesCount = storePurchases.Count(p => p.Status == PurchaseStatus.PartiallyCompleted),
                PartiallyCompletedPurchasesAmount = storePurchases.Where(p => p.Status == PurchaseStatus.PartiallyCompleted).Sum(p => p.AmountPaid)
            };
        }).ToList();

        return OperationResult<List<PurchaseReportDto>>.SuccessResult(results);
    }
}
