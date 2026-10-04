using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Stores.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using Advertisement.Infrastructure.Persistence.Repositories.Common;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

internal class StoreRepository(ApplicationDbContext dbContext, IMapper mapper) : BaseAsyncRepository<Store>(dbContext), IStoreRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<PaginatedResponse<StoreResponse>> GetAllAsync(StorePageParameters pageParameters)
    {
        var query = TableNoTracking.Where(c => c.DeletedTime == null);

        if (!string.IsNullOrEmpty(pageParameters.Search))
        {
            query = query.Where(c => c.Name.Contains(pageParameters.Search));
        }

        if (pageParameters.Status.HasValue)
        {
            query = query.Where(c => c.Status == pageParameters.Status.Value);
        }

        var totalCount = query.Count();

        var stores = await query
            .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
            .Take(pageParameters.PageSize)
            .ToListAsync();

        var response = new PaginatedResponse<StoreResponse>(mapper.Map<List<StoreResponse>>(stores), totalCount, pageParameters.PageNumber, pageParameters.PageSize);

        return response;
    }

    public Task<List<StoreLookupResponse>> GetLookupAsync()
    {
        return TableNoTracking
            .Where(c => c.DeletedTime == null)
            .Select(c => new StoreLookupResponse
            {
                Id = c.Id,
                Name = c.Name
            })
            .ToListAsync();
    }

    async Task IStoreRepository.AddAsync(Store store)
    {
        await base.AddAsync(store);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<Store?> GetByIdAsync(int id)
    {
        return await _dbContext.Stores
            .FirstOrDefaultAsync(c => c.Id == id && c.DeletedTime == null);
    }

    public async Task UpdateAsync(Store store)
    {
        _dbContext.Stores.Update(store);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(Store store)
    {
        _dbContext.Stores.Remove(store);
        await _dbContext.SaveChangesAsync();
    }
}
