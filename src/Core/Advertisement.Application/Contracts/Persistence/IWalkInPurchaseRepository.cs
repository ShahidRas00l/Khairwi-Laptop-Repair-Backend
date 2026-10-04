using Advertisement.Application.Features.Purchases.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IWalkInPurchaseRepository
{
    Task CreateAsync(WalkInPurchase walkInPurchase);
    Task<WalkInPurchase> GetByIdAsync(int purchaseId);
    Task UpdateStatusAsync(WalkInPurchase walkInPurchase, decimal paidOutAmount = 0);

    Task<PaginatedResponse<PurchaseListResponse>> GetListAsync(PurchasesPageParameters purchasesPageParameters);
    Task UpdateAsync(WalkInPurchase purchase);
}
