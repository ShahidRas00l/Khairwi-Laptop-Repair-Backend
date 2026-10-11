using Advertisement.Application.Features.Customers.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface ICustomerRepository
{
    Task AddAsync(Customer entity);
    Task UpdateAsync(Customer entity);
    Task DeleteAsync(Customer entity);
    Task<PaginatedResponse<CustomerResponse>> GetAllAsync(CustomerPageParameters pageParameters);
    Task<Customer?> GetByIdAsync(int id);
    Task<Customer?> GetByUserIdAsync(int userId);
}
