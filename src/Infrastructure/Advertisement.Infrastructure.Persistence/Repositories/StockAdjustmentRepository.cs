using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.StockAdjustments.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using Advertisement.Infrastructure.Persistence.Repositories.Common;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

internal class StockAdjustmentRepository(ApplicationDbContext dbContext, IMapper mapper) : BaseAsyncRepository<StockAdjustment>(dbContext), IStockAdjustmentRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private readonly IMapper _mapper = mapper;
    public async Task CreateAsync(StockAdjustment entity)
    {
        await _dbContext.StockAdjustments.AddAsync(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<PaginatedResponse<StockAdjustmentResponse>> GetAllAsync(StockAdjustmentPageParameters pageParameters)
    {
        var query = _dbContext.StockAdjustments
            .Include(sa => sa.Product)
            .Include(sa => sa.AdjustedBy)
            .Where(sa => sa.DeletedTime == null);

        if (pageParameters.StoreId.HasValue)
        {
            query = query.Where(sa => sa.StoreId == pageParameters.StoreId.Value);
        }

        if (pageParameters.ProductId.HasValue)
        {
            query = query.Where(sa => sa.ProductId == pageParameters.ProductId.Value);
        }
        // add search term 
        if (!string.IsNullOrWhiteSpace(pageParameters.Search))
        {
            query = query.Where(sa => sa.Product.Name.Contains(pageParameters.Search));
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(sa => sa.AdjustmentDateTime)
            .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
            .Take(pageParameters.PageSize)
            .ToListAsync();

        var responses = items.Select(sa => new StockAdjustmentResponse
        {
            Id = sa.Id,
            ProductId = sa.ProductId,
            ProductName = sa.Product.Name,
            Color = sa.Product.Color,
            ModelNumber = sa.Product.ModelNumber,
            Quantity = sa.Quantity,
            PreviousQuantity = sa.PreviousQuantity,
            NewQuantity = sa.NewQuantity,
            Type = sa.Type.ToString(),
            AdjustedById = sa.AdjustedById,
            AdjustedByName = sa.AdjustedBy.FullName,
            AdjustmentDateTime = sa.AdjustmentDateTime
        }).ToList();

        return new PaginatedResponse<StockAdjustmentResponse>(responses, totalCount, pageParameters.PageNumber, pageParameters.PageSize);
    }
}
