using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Suppliers.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using Advertisement.Infrastructure.Persistence.Repositories.Common;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

internal class SupplierRepository(ApplicationDbContext dbContext, IMapper mapper) : BaseAsyncRepository<Supplier>(dbContext), ISupplierRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<PaginatedResponse<SupplierResponse>> GetAllAsync(SupplierPageParameters pageParameters)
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

        var clients = await query
            .OrderBy(c => c.SortNumber)
            .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
            .Take(pageParameters.PageSize)
            .ToListAsync();

        var response = new PaginatedResponse<SupplierResponse>(mapper.Map<List<SupplierResponse>>(clients), totalCount, pageParameters.PageNumber, pageParameters.PageSize);

        return response;
    }

    public Task<List<SupplierLookupResponse>> GetLookupAsync()
    {
        return TableNoTracking
            .Where(c => c.DeletedTime == null)
            .OrderBy(c => c.SortNumber)
            .Select(c => new SupplierLookupResponse
            {
                Id = c.Id,
                Name = c.Name,
                SortNumber = c.SortNumber
            })
            .ToListAsync();

    }

    public Task<List<SupplierLookupResponse>> GetLookupByIdsAsync(List<int> ids)
    {
        return TableNoTracking
            .Where(c => ids.Contains(c.Id) && c.DeletedTime == null)
            .OrderBy(c => c.SortNumber)
            .Select(c => new SupplierLookupResponse
            {
                Id = c.Id,
                Name = c.Name,
                SortNumber = c.SortNumber
            })
            .ToListAsync();
    }

    async Task ISupplierRepository.AddAsync(Supplier client)
    {
        await base.AddAsync(client);

        await _dbContext.SaveChangesAsync();
    }

    public async Task<int> GetMaxSortNumberAsync()
    {
        var maxSortNumber = await TableNoTracking
            .Where(c => c.DeletedTime == null)
            .MaxAsync(c => (int?)c.SortNumber);

        return maxSortNumber ?? 0;
    }

    public async Task<(int active, int total)> GetActiveSuppliersCountAsync()
    {
        var total = await _dbContext.Suppliers
            .Where(c => c.DeletedTime == null)
            .CountAsync();

        var active = await _dbContext.Suppliers
            .Where(c => c.DeletedTime == null)
            .CountAsync(c => c.Status == 1);

        return (active, total);
    }

    public Task<Supplier> GetByIdAsync(int id)
    {
        return _dbContext.Suppliers
            .FirstOrDefaultAsync(c => c.Id == id && c.DeletedTime == null);
    }

    public async Task UpdateAsync(Supplier client)
    {
        _dbContext.Suppliers.Update(client);
        await _dbContext.SaveChangesAsync();
    }
}
