using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.CustomerQueries;
using Advertisement.Application.Features.CustomerQueries.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

internal class CustomerQueryRepository(ApplicationDbContext dbContext) : ICustomerQueryRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task AddAsync(CustomerQuery entity)
    {
        await _dbContext.Set<CustomerQuery>().AddAsync(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(CustomerQuery entity)
    {
        _dbContext.Set<CustomerQuery>().Update(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<CustomerQuery?> GetByIdAsync(int id)
    {
        return await _dbContext.Set<CustomerQuery>()
            .Include(x => x.Customer)
            .FirstOrDefaultAsync(x => x.Id == id && x.DeletedTime == null);
    }

    public async Task<PaginatedResponse<CustomerQueryResponse>> GetAllAsync(CustomerQueryPageParameters pageParameters)
    {
        var query = _dbContext.Set<CustomerQuery>()
            .Include(x => x.Customer)
            .AsNoTracking()
            .Where(x => x.DeletedTime == null);

        if (pageParameters.CustomerId.HasValue)
            query = query.Where(x => x.CustomerId == pageParameters.CustomerId.Value);
        else if (pageParameters.StoreId.HasValue)
            query = query.Where(x => x.StoreId == pageParameters.StoreId);

        if (pageParameters.Status.HasValue)
            query = query.Where(x => x.Status == pageParameters.Status.Value);

        if (!string.IsNullOrWhiteSpace(pageParameters.Search))
        {
            var s = pageParameters.Search;
            query = query.Where(x =>
                x.Number.Contains(s) ||
                x.Subject.Contains(s) ||
                x.Message.Contains(s) ||
                x.Customer.Name.Contains(s));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.CreatedTime)
            .Skip((Math.Max(pageParameters.PageNumber, 1) - 1) * pageParameters.PageSize)
            .Take(pageParameters.PageSize)
            .ToListAsync();

        return new PaginatedResponse<CustomerQueryResponse>(
            items.Select(CustomerQueryMapper.ToResponse).ToList(),
            totalCount,
            Math.Max(pageParameters.PageNumber, 1),
            pageParameters.PageSize);
    }
}
