using Advertisement.Application.Features.BookRepairs.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IBookRepairRepository
{
    Task AddAsync(BookRepair entity);
    Task UpdateAsync(BookRepair entity);
    Task DeleteAsync(BookRepair entity);
    Task<BookRepair?> GetByIdAsync(int id);
    Task<PaginatedResponse<BookRepairResponse>> GetAllAsync(BookRepairPageParameters pageParameters);
}
