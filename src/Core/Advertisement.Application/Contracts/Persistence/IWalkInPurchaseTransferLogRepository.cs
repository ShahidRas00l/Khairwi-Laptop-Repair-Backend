using Advertisement.Application.Features.Purchases.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IWalkInPurchaseTransferLogRepository
{
    Task AddAsync(WalkInPurchaseTransferLog entity);
    Task<List<WalkInPurchaseTransferLogResponse>> GetByWalkInPurchaseIdAsync(int walkInPurchaseId);
    Task<PaginatedResponse<WalkInPurchaseTransferLogResponse>> GetAllAsync(WalkInPurchaseTransferLogPageParameters pageParameters);
    Task<WalkInPurchaseTransferLog?> GetByIdAsync(int id);
}
