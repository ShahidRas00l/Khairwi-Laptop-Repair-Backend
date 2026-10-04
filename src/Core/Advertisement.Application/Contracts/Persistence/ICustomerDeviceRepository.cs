using Advertisement.Application.Features.CustomerDevices.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface ICustomerDeviceRepository
{
    Task AddAsync(CustomerDevice entity);
    Task UpdateAsync(CustomerDevice entity);
    Task DeleteAsync(CustomerDevice entity);
    Task<PaginatedResponse<CustomerDeviceResponse>> GetAllAsync(CustomerDevicePageParameters pageParameters);
    Task<CustomerDevice?> GetByIdAsync(int id);
}
