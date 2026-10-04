using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.PaidOut.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class PaidOutRepository(ApplicationDbContext dbContext, IMapper mapper) : IPaidOutRepository
{
    public async Task AddAsync(PaidOut paidOut)
    {
        await dbContext.PaidOuts.AddAsync(paidOut);
        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(PaidOut paidOut)
    {
        dbContext.PaidOuts.Remove(paidOut);
        await dbContext.SaveChangesAsync();
    }

    public async Task<PaidOut> GetAsync(int id)
    {
        return await dbContext.PaidOuts.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<decimal> GetTotalByPurchaseIdAsync(int purchaseId)
    {
        return await dbContext.PaidOuts
            .Where(p => p.DeletedTime == null && p.PurchaseId == purchaseId)
            .SumAsync(p => (decimal?)p.Amount) ?? 0;
    }

    public async Task<PaginatedResponse<PaidOutResponse>> GetListAsync(PaidOutSearchParameters pageParameters)
    {
        var query = dbContext.PaidOuts
            .AsNoTracking()
            .Where(i => i.DeletedTime == null && i.StoreId == pageParameters.StoreId)
            .AsQueryable();

        if (!string.IsNullOrEmpty(pageParameters.Search))
        {
            query = query.Where(i => i.Description.Contains(pageParameters.Search));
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

        var mappedResponse = mapper.Map<List<PaidOutResponse>>(invoices);

        return new PaginatedResponse<PaidOutResponse>
        (
          mappedResponse,
          totalCount,
          pageParameters.PageNumber,
          pageParameters.PageSize
        );
    }

    public async Task UpdateAsync(PaidOut paidOut)
    {
        dbContext.PaidOuts.Update(paidOut);
        await dbContext.SaveChangesAsync();
    }
}
