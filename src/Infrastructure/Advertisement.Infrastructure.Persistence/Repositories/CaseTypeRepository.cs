using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.CaseType.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using Advertisement.Infrastructure.Persistence.Repositories.Common;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

internal class CaseTypeRepository(ApplicationDbContext dbContext, IMapper mapper) : BaseAsyncRepository<CaseType>(dbContext), ICaseTypeRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<PaginatedResponse<CaseTypeResponse>> GetAllAsync(CaseTypePageParameters pageParameters)
    {
        var query = TableNoTracking.Include(c => c.Products).Where(c => c.DeletedTime == null && c.StoreId == pageParameters.StoreId);
        if (!string.IsNullOrEmpty(pageParameters.Search))
        {
            query = query.Where(c => c.Name.Contains(pageParameters.Search));
        }
        var totalCount = query.Count();
        var items = await query
            .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
            .Take(pageParameters.PageSize)
            .ToListAsync();
        var response = new PaginatedResponse<CaseTypeResponse>(mapper.Map<List<CaseTypeResponse>>(items), totalCount, pageParameters.PageNumber, pageParameters.PageSize);
        return response;
    }

    public Task<List<CaseTypeLookupResponse>> GetLookupAsync()
    {
        return TableNoTracking
            .Where(c => c.DeletedTime == null)
            .Select(c => new CaseTypeLookupResponse
            {
                Id = c.Id,
                Name = c.Name
            })
            .ToListAsync();
    }

    async Task ICaseTypeRepository.AddAsync(CaseType entity)
    {
        await base.AddAsync(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<CaseType?> GetByIdAsync(int id)
    {
        return await _dbContext.CaseTypes
            .FirstOrDefaultAsync(c => c.Id == id && c.DeletedTime == null);
    }

    public async Task UpdateAsync(CaseType entity)
    {
        _dbContext.CaseTypes.Update(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(CaseType entity)
    {
        _dbContext.CaseTypes.Remove(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<List<CaseType>> GetAllAsync(int storeId)
    {
        return await _dbContext.CaseTypes
            .Where(c => c.StoreId == storeId && c.DeletedTime == null)
            .ToListAsync();
    }
}
