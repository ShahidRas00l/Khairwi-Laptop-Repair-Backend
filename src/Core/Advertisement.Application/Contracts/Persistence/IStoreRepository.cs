using Advertisement.Application.Features.Stores.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IStoreRepository
{
    Task AddAsync(Store store);
    Task UpdateAsync(Store store);
    Task DeleteAsync(Store store);
    Task<PaginatedResponse<StoreResponse>> GetAllAsync(StorePageParameters pageParameters);
    Task<Store?> GetByIdAsync(int id);
    Task<List<StoreLookupResponse>> GetLookupAsync();
}
