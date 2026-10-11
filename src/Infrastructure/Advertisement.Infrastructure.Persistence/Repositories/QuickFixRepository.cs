using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.QuickFixes;
using Advertisement.Application.Features.QuickFixes.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

internal class QuickFixRepository(ApplicationDbContext dbContext) : IQuickFixRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task AddAsync(QuickFixRequest entity)
    {
        await _dbContext.Set<QuickFixRequest>().AddAsync(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(QuickFixRequest entity)
    {
        _dbContext.Set<QuickFixRequest>().Update(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<QuickFixRequest?> GetByIdAsync(int id)
    {
        return await _dbContext.Set<QuickFixRequest>()
            .Include(x => x.Customer)
            .Include(x => x.AssignedTechnicianUser)
            .FirstOrDefaultAsync(x => x.Id == id && x.DeletedTime == null);
    }

    public async Task<PaginatedResponse<QuickFixResponse>> GetAllAsync(QuickFixPageParameters pageParameters)
    {
        var query = _dbContext.Set<QuickFixRequest>()
            .Include(x => x.Customer)
            .Include(x => x.AssignedTechnicianUser)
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
                x.DeviceName.Contains(s) ||
                x.ContactNumber.Contains(s) ||
                x.Address.Contains(s) ||
                x.Customer.Name.Contains(s));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.CreatedTime)
            .Skip((Math.Max(pageParameters.PageNumber, 1) - 1) * pageParameters.PageSize)
            .Take(pageParameters.PageSize)
            .ToListAsync();

        return new PaginatedResponse<QuickFixResponse>(
            items.Select(QuickFixMapper.ToResponse).ToList(),
            totalCount,
            Math.Max(pageParameters.PageNumber, 1),
            pageParameters.PageSize);
    }
}
