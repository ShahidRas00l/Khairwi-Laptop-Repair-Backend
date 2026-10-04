using Advertisement.Application.Features.CaseSeries.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface ICaseSeriesRepository
{
    Task AddAsync(CaseSeries entity);
    Task UpdateAsync(CaseSeries entity);
    Task DeleteAsync(CaseSeries entity);
    Task<PaginatedResponse<CaseSeriesResponse>> GetAllAsync(CaseSeriesPageParameters pageParameters);
    Task<CaseSeries?> GetByIdAsync(int id);
    Task<List<CaseSeriesLookupResponse>> GetLookupAsync();
}
