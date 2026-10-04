using Advertisement.Application.Features.StoreDevices.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IStoreDeviceRepository
{
    Task AddAsync(StoreDevice entity);
    Task UpdateAsync(StoreDevice entity);
    Task<PaginatedResponse<StoreDeviceResponse>> GetAllAsync(StoreDevicePageParameters pageParameters);
    Task<StoreDevice?> GetByIdAsync(int id);
    Task<StoreDevice?> GetByDeviceIdentifierAsync(string deviceIdentifier);
}