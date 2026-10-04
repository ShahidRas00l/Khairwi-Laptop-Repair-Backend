using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Returns.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class ReturnRepository(ApplicationDbContext dbContext, IMapper mapper) : IReturnRepository
{
    public async Task AddAsync(Return entity)
    {
        await dbContext.Returns.AddAsync(entity);
        await dbContext.SaveChangesAsync();
    }

    public async Task<PaginatedResponse<ReturnsListResponse>> GetAllAsync(ReturnsListPageParameters pageParameters)
    {
        var query = dbContext.Returns
            .Include(i => i.ReturnedBy)
            .Include(i => i.Order)
            .AsNoTracking()
            .Where(i => i.DeletedTime == null && i.StoreId == pageParameters.StoreId)
            .AsQueryable();

        if (!string.IsNullOrEmpty(pageParameters.Search))
        {
            query = query.Where(i => i.ReturnedBy.FullName.Contains(pageParameters.Search) || i.Order.Number.Contains(pageParameters.Search));
        }

        if (pageParameters.FromDate.HasValue)
        {
            query = query.Where(o => o.CreatedTime >= pageParameters.FromDate.Value);
        }

        if (pageParameters.ToDate.HasValue)
        {
            query = query.Where(o => o.CreatedTime <= pageParameters.ToDate.Value);
        }

        var totalCount = await query.CountAsync();

        var invoices = await query
            .OrderByDescending(i => i.CreatedTime)
            .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
            .Take(pageParameters.PageSize)
            .ToListAsync();

        var mappedResponse = mapper.Map<List<ReturnsListResponse>>(invoices);

        return new PaginatedResponse<ReturnsListResponse>
        (
          mappedResponse,
          totalCount,
          pageParameters.PageNumber,
          pageParameters.PageSize
        );
    }

    public async Task<Return?> GetByIdAsync(int id)
    {
        return await dbContext.Returns
            .Include(r => r.Items)
            .Include(r => r.Order)
            .Include(r => r.ReturnedBy)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<List<Return>> GetByOrderIdAsync(int orderId)
    {
        return await dbContext.Returns
            .Where(r => r.OrderId == orderId)
            .Include(r => r.Items)
            .ToListAsync();
    }
}

public class ReturnItemRepository(ApplicationDbContext dbContext) : IReturnItemRepository
{
    public async Task AddAsync(ReturnItem entity)
    {
        await dbContext.ReturnItems.AddAsync(entity);
        await dbContext.SaveChangesAsync();
    }

    public async Task<List<ReturnItem>> GetByReturnIdAsync(int returnId)
    {
        return await dbContext.ReturnItems
            .Where(ri => ri.ReturnId == returnId)
            .ToListAsync();
    }
}
