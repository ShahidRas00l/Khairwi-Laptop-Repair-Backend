using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Purchases.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using Advertisement.Infrastructure.Persistence.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

internal class WalkInPurchaseTransferLogRepository(ApplicationDbContext dbContext) : BaseAsyncRepository<WalkInPurchaseTransferLog>(dbContext), IWalkInPurchaseTransferLogRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task AddAsync(WalkInPurchaseTransferLog entity)
    {
        await base.AddAsync(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<List<WalkInPurchaseTransferLogResponse>> GetByWalkInPurchaseIdAsync(int walkInPurchaseId)
    {
        return await _dbContext.WalkInPurchaseTransferLogs
            .Where(log => log.WalkInPurchaseId == walkInPurchaseId && log.DeletedTime == null)
            .Include(log => log.FromStore)
            .Include(log => log.ToStore)
            .Include(log => log.TransferredByUser)
            .OrderByDescending(log => log.CreatedTime)
            .Select(log => new WalkInPurchaseTransferLogResponse
            {
                Id = log.Id,
                WalkInPurchaseId = log.WalkInPurchaseId,
                FromStoreId = log.FromStoreId,
                FromStoreName = log.FromStore.Name,
                ToStoreId = log.ToStoreId,
                ToStoreName = log.ToStore.Name,
                TransferredBy = log.TransferredByUser.FullName,
                Notes = log.Notes,
                CreatedTime = log.CreatedTime
            })
            .ToListAsync();
    }

    public async Task<PaginatedResponse<WalkInPurchaseTransferLogResponse>> GetAllAsync(WalkInPurchaseTransferLogPageParameters pageParameters)
    {
        var query = _dbContext.WalkInPurchaseTransferLogs
            .Where(log => log.DeletedTime == null)
            .Include(log => log.FromStore)
            .Include(log => log.ToStore)
            .Include(log => log.TransferredByUser)
            .AsQueryable();

        // Filter by WalkInPurchaseId if provided
        if (pageParameters.WalkInPurchaseId.HasValue)
        {
            query = query.Where(log => log.WalkInPurchaseId == pageParameters.WalkInPurchaseId.Value);
        }

        // Filter by FromStoreId if provided
        if (pageParameters.FromStoreId.HasValue)
        {
            query = query.Where(log => log.FromStoreId == pageParameters.FromStoreId.Value);
        }

        // Filter by ToStoreId if provided
        if (pageParameters.ToStoreId.HasValue)
        {
            query = query.Where(log => log.ToStoreId == pageParameters.ToStoreId.Value);
        }

        // Filter by StoreId (either FromStoreId or ToStoreId if provided)
        if (pageParameters.StoreId.HasValue)
        {
            query = query.Where(log => log.FromStoreId == pageParameters.StoreId.Value || log.ToStoreId == pageParameters.StoreId.Value);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(log => log.CreatedTime)
            .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
            .Take(pageParameters.PageSize)
            .Select(log => new WalkInPurchaseTransferLogResponse
            {
                Id = log.Id,
                WalkInPurchaseId = log.WalkInPurchaseId,
                FromStoreId = log.FromStoreId,
                FromStoreName = log.FromStore.Name,
                ToStoreId = log.ToStoreId,
                ToStoreName = log.ToStore.Name,
                TransferredBy = log.TransferredByUser.FullName,
                Notes = log.Notes,
                CreatedTime = log.CreatedTime
            })
            .ToListAsync();

        var response = new PaginatedResponse<WalkInPurchaseTransferLogResponse>(items, totalCount, pageParameters.PageNumber, pageParameters.PageSize);
        return response;
    }

    public async Task<WalkInPurchaseTransferLog?> GetByIdAsync(int id)
    {
        return await _dbContext.WalkInPurchaseTransferLogs
            .Include(log => log.FromStore)
            .Include(log => log.ToStore)
            .Include(log => log.TransferredByUser)
            .FirstOrDefaultAsync(log => log.Id == id && log.DeletedTime == null);
    }
}
