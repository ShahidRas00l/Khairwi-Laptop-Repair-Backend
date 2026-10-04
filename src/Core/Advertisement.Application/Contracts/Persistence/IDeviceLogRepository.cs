using Advertisement.Application.Features.DeviceLogs.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using Advertisement.Domain.Enums;

namespace Advertisement.Application.Contracts.Persistence;

public interface IDeviceLogRepository
{
    Task AddAsync(DeviceLog deviceLog, CancellationToken ct = default);
    Task<List<DeviceLog>> GetByDeviceIdAsync(int deviceId, CancellationToken ct = default);
    Task<List<DeviceLog>> GetByStoreIdAsync(int storeId, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<PaginatedResponse<DeviceLog>> GetPagedAsync(DeviceLogPageParameters parameters, CancellationToken ct = default);
}