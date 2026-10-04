using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.BookRepairs.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using Advertisement.Infrastructure.Persistence.Repositories.Common;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

internal class BookRepairRepository(ApplicationDbContext dbContext, IMapper mapper) : BaseAsyncRepository<BookRepair>(dbContext), IBookRepairRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task AddAsync(BookRepair entity)
    {
        await base.AddAsync(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(BookRepair entity)
    {
        _dbContext.Set<BookRepair>().Update(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(BookRepair entity)
    {
        _dbContext.Set<BookRepair>().Remove(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<BookRepair?> GetByIdAsync(int id)
    {
        return await _dbContext.Set<BookRepair>()
            .FirstOrDefaultAsync(x => x.Id == id && x.DeletedTime == null);
    }

    public async Task<PaginatedResponse<BookRepairResponse>> GetAllAsync(BookRepairPageParameters pageParameters)
    {
        var query = _dbContext.Set<BookRepair>()
            .Where(x => x.DeletedTime == null && x.StoreId == pageParameters.StoreId)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(pageParameters.Search))
        {
            query = query.Where(x =>
                x.Name.Contains(pageParameters.Search) ||
                x.Contact.Contains(pageParameters.Search) ||
                x.Make.Contains(pageParameters.Search) ||
                x.Model.Contains(pageParameters.Search) ||
                x.DeviceName.Contains(pageParameters.Search) ||
                (x.Imei != null && x.Imei.Contains(pageParameters.Search)));
        }

        if (pageParameters.Status.HasValue)
        {
            query = query.Where(x => x.Status == pageParameters.Status.Value);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.CreatedTime)
            .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
            .Take(pageParameters.PageSize)
            .ToListAsync();

        return new PaginatedResponse<BookRepairResponse>(
            mapper.Map<List<BookRepairResponse>>(items),
            totalCount,
            pageParameters.PageNumber,
            pageParameters.PageSize);
    }
}
