using Advertisement.Application.Features.PaidOut.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IPaidOutRepository
{
    Task AddAsync(PaidOut paidOut);

    Task<PaidOut?> GetAsync(int id);

    Task UpdateAsync(PaidOut paidOut);

    Task DeleteAsync(PaidOut paidOut);

    Task<PaginatedResponse<PaidOutResponse>> GetListAsync(PaidOutSearchParameters pageParameters);

    Task<decimal> GetTotalByPurchaseIdAsync(int purchaseId);
}
