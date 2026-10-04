using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.CaseSeries.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using Advertisement.Infrastructure.Persistence.Repositories.Common;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

internal class CaseSeriesRepository(ApplicationDbContext dbContext, IMapper mapper) : BaseAsyncRepository<CaseSeries>(dbContext), ICaseSeriesRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<PaginatedResponse<CaseSeriesResponse>> GetAllAsync(CaseSeriesPageParameters pageParameters)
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
        var response = new PaginatedResponse<CaseSeriesResponse>(mapper.Map<List<CaseSeriesResponse>>(items), totalCount, pageParameters.PageNumber, pageParameters.PageSize);
        return response;
    }

    public Task<List<CaseSeriesLookupResponse>> GetLookupAsync()
    {
        return TableNoTracking
            .Where(c => c.DeletedTime == null)
            .Select(c => new CaseSeriesLookupResponse
            {
                Id = c.Id,
                Name = c.Name
            })
            .ToListAsync();
    }

    async Task ICaseSeriesRepository.AddAsync(CaseSeries entity)
    {
        await base.AddAsync(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<CaseSeries?> GetByIdAsync(int id)
    {
        return await _dbContext.CaseSeries
            .FirstOrDefaultAsync(c => c.Id == id && c.DeletedTime == null);
    }

    public async Task UpdateAsync(CaseSeries entity)
    {
        _dbContext.CaseSeries.Update(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(CaseSeries entity)
    {
        _dbContext.CaseSeries.Remove(entity);
        await _dbContext.SaveChangesAsync();
    }
}
