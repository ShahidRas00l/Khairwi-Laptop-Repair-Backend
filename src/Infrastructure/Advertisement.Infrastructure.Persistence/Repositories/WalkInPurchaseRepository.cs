using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Purchases.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using Advertisement.Domain.Enums;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class WalkInPurchaseRepository(ApplicationDbContext dbContext, IMapper mapper) : IWalkInPurchaseRepository
{
    public async Task CreateAsync(WalkInPurchase walkInPurchase)
    {
        await dbContext.WalkInPurchases.AddAsync(walkInPurchase);

        await dbContext.SaveChangesAsync();
    }

    public Task<WalkInPurchase> GetByIdAsync(int purchaseId)
    {
        return dbContext.WalkInPurchases.Include(p => p.TransferredFromStore).FirstOrDefaultAsync(c => c.Id == purchaseId && c.DeletedTime == null);
    }

    public async Task<PaginatedResponse<PurchaseListResponse>> GetListAsync(PurchasesPageParameters pageParameters)
    {
        var query = dbContext.WalkInPurchases.Where(c => c.DeletedTime == null && c.StoreId == pageParameters.StoreId);

        if (pageParameters.FromDate.HasValue)
        {
            var from = pageParameters.FromDate.Value.Date;
            query = query.Where(c => c.CreatedTime.Date >= from);
        }

        if (pageParameters.ToDate.HasValue)
        {
            var to = pageParameters.ToDate.Value.Date;
            query = query.Where(c => c.CreatedTime.Date <= to);
        }

        if (!string.IsNullOrEmpty(pageParameters.Search))
        {
            query = query.Where(c => c.ImeiOrSerial.Contains(pageParameters.Search) || c.SellerName.Contains(pageParameters.Search));
        }

        var totalCount = query.Count();

        var clients = await query
            .Include(p => p.TransferredFromStore)
            .OrderByDescending(p => p.CreatedTime)
            .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
            .Take(pageParameters.PageSize)
            .ToListAsync();

        var response = new PaginatedResponse<PurchaseListResponse>(mapper.Map<List<PurchaseListResponse>>(clients), totalCount, pageParameters.PageNumber, pageParameters.PageSize);

        return response;
    }

    public async Task UpdateAsync(WalkInPurchase purchase)
    {
        dbContext.WalkInPurchases.Update(purchase);
        await dbContext.SaveChangesAsync();
    }

    public async Task UpdateStatusAsync(WalkInPurchase walkInPurchase, decimal paidOutAmount = 0)
    {
        if (paidOutAmount > 0 && (walkInPurchase.Status == PurchaseStatus.Completed || walkInPurchase.Status == PurchaseStatus.PartiallyCompleted))
        {
            walkInPurchase.TotalPaidOutAmount += paidOutAmount;
        }

        dbContext.WalkInPurchases.Update(walkInPurchase);

        if (paidOutAmount > 0 && (walkInPurchase.Status == PurchaseStatus.Completed || walkInPurchase.Status == PurchaseStatus.PartiallyCompleted))
        {
            var paidOut = new PaidOut
            {
                CreatedTime = DateTime.UtcNow,
                Description = walkInPurchase.Description,
                Amount = paidOutAmount,
                StoreId = walkInPurchase.StoreId,
                PurchaseId = walkInPurchase.Id,
            };

            await dbContext.PaidOuts.AddAsync(paidOut);
        }

        if (walkInPurchase.Status == PurchaseStatus.BankTransfered)
        {
            var transaction = new Transaction
            {
                Description = $"Bank transfer payment for walk-in purchase ({walkInPurchase.SellerName})",
                ReferenceNumber = $"P-{walkInPurchase.Id}",
                Amount = walkInPurchase.AmountPaid,
                Date = DateTime.UtcNow,
                Status = 1, // Paid
                Type = TransactionType.Expense,
                StoreId = walkInPurchase.StoreId,
            };

            await dbContext.Transactions.AddAsync(transaction);
        }

        await dbContext.SaveChangesAsync();
    }
}
