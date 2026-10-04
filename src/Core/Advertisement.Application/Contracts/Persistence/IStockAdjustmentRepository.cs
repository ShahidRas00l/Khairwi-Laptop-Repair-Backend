using Advertisement.Application.Features.StockAdjustments.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IStockAdjustmentRepository
{
    Task CreateAsync(StockAdjustment entity);
    Task<PaginatedResponse<StockAdjustmentResponse>> GetAllAsync(StockAdjustmentPageParameters pageParameters);
}
