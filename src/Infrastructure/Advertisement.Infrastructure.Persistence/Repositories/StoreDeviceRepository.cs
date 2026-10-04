using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.StoreDevices.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using Advertisement.Infrastructure.Persistence.Repositories.Common;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

internal class StoreDeviceRepository(ApplicationDbContext dbContext, IMapper mapper) : BaseAsyncRepository<StoreDevice>(dbContext), IStoreDeviceRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private readonly IMapper _mapper = mapper;

    public async Task<PaginatedResponse<StoreDeviceResponse>> GetAllAsync(StoreDevicePageParameters pageParameters)
    {
        var query = TableNoTracking
            .Include(x => x.Store)
            .Where(x => x.DeletedTime == null);

        if (!string.IsNullOrWhiteSpace(pageParameters.Search))
        {
            query = query.Where(x => x.DeviceIdentifier.Contains(pageParameters.Search) ||
                                     x.DeviceName.Contains(pageParameters.Search) ||
                                     (x.FriendlyName != null && x.FriendlyName.Contains(pageParameters.Search)) ||
                                     (x.TerminalId != null && x.TerminalId.Contains(pageParameters.Search)) ||
                                     (x.Store != null && x.Store.Name.Contains(pageParameters.Search)));
        }

        if (pageParameters.StoreId.HasValue)
        {
            query = query.Where(x => x.StoreId == pageParameters.StoreId.Value);
        }

        if (pageParameters.IsAssigned.HasValue)
        {
            query = query.Where(x => x.IsAssigned == pageParameters.IsAssigned.Value);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.CreatedTime)
            .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
            .Take(pageParameters.PageSize)
            .ProjectTo<StoreDeviceResponse>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new PaginatedResponse<StoreDeviceResponse>(items, totalCount, pageParameters.PageNumber, pageParameters.PageSize);
    }

    async Task IStoreDeviceRepository.AddAsync(StoreDevice entity)
    {
        await base.AddAsync(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<StoreDevice?> GetByIdAsync(int id)
    {
        return await _dbContext.StoreDevices
            .Include(x => x.Store)
            .FirstOrDefaultAsync(x => x.Id == id && x.DeletedTime == null);
    }

    public async Task<StoreDevice?> GetByDeviceIdentifierAsync(string deviceIdentifier)
    {
        return await _dbContext.StoreDevices
            .Include(x => x.Store)
            .FirstOrDefaultAsync(x => x.DeviceIdentifier == deviceIdentifier && x.DeletedTime == null);
    }

    public async Task UpdateAsync(StoreDevice entity)
    {
        _dbContext.StoreDevices.Update(entity);
        await _dbContext.SaveChangesAsync();
    }
}