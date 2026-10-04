using Advertisement.Application.Features.CustomerDevices.Dtos;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface ICustomerDeviceStatusLogRepository
{
    Task AddAsync(CustomerDeviceStatusLog entity);
    Task<List<CustomerDeviceStatusLogResponse>> GetAllAsync(int customerDeviceId, int storeId);
    Task<CustomerDeviceStatusLog?> GetByIdAsync(int id);
}
