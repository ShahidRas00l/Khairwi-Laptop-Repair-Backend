using Advertisement.Application.Features.Returns.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IReturnRepository
{
    Task AddAsync(Return entity);
    Task<PaginatedResponse<ReturnsListResponse>> GetAllAsync(ReturnsListPageParameters pageParameters);
    Task<Return?> GetByIdAsync(int id);
    Task<List<Return>> GetByOrderIdAsync(int orderId);
}

public interface IReturnItemRepository
{
    Task AddAsync(ReturnItem entity);
    Task<List<ReturnItem>> GetByReturnIdAsync(int returnId);
}
