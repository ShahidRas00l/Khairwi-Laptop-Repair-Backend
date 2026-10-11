using Advertisement.Application.Features.QuickFixes.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IQuickFixRepository
{
    Task AddAsync(QuickFixRequest entity);
    Task UpdateAsync(QuickFixRequest entity);
    Task<QuickFixRequest?> GetByIdAsync(int id);
    Task<PaginatedResponse<QuickFixResponse>> GetAllAsync(QuickFixPageParameters pageParameters);
}
