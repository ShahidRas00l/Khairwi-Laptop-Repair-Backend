using Advertisement.Application.Features.CaseType.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface ICaseTypeRepository
{
    Task AddAsync(CaseType entity);
    Task UpdateAsync(CaseType entity);
    Task DeleteAsync(CaseType entity);
    Task<PaginatedResponse<CaseTypeResponse>> GetAllAsync(CaseTypePageParameters pageParameters);
    Task<CaseType?> GetByIdAsync(int id);
    Task<List<CaseTypeLookupResponse>> GetLookupAsync();

    Task<List<CaseType>> GetAllAsync(int storeId);
}
