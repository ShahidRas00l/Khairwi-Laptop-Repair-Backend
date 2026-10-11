using Advertisement.Application.Features.CustomerQueries.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface ICustomerQueryRepository
{
    Task AddAsync(CustomerQuery entity);
    Task UpdateAsync(CustomerQuery entity);
    Task<CustomerQuery?> GetByIdAsync(int id);
    Task<PaginatedResponse<CustomerQueryResponse>> GetAllAsync(CustomerQueryPageParameters pageParameters);
}
