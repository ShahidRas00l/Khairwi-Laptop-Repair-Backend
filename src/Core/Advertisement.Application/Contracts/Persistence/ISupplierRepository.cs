using Advertisement.Application.Features.Suppliers.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface ISupplierRepository
{
    Task AddAsync(Supplier client);

    Task<(int active, int total)> GetActiveSuppliersCountAsync();

    Task<PaginatedResponse<SupplierResponse>> GetAllAsync(SupplierPageParameters pageParameters);

    Task<List<SupplierLookupResponse>> GetLookupAsync();

    Task<List<SupplierLookupResponse>> GetLookupByIdsAsync(List<int> ids);

    Task<Supplier> GetByIdAsync(int id);

    Task<int> GetMaxSortNumberAsync();

    Task UpdateAsync(Supplier client);
}
