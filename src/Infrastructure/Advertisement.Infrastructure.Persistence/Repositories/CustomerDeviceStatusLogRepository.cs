using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.CustomerDevices.Dtos;
using Advertisement.Domain.Entities;
using Advertisement.Infrastructure.Persistence.Repositories.Common;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

internal class CustomerDeviceStatusLogRepository(ApplicationDbContext dbContext, IMapper mapper) : BaseAsyncRepository<CustomerDeviceStatusLog>(dbContext), ICustomerDeviceStatusLogRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private readonly IMapper _mapper = mapper;

    public async Task<List<CustomerDeviceStatusLogResponse>> GetAllAsync(int customerDeviceId, int storeId)
    {
        var items = await TableNoTracking
            .Where(cdsl => cdsl.DeletedTime == null 
                        && cdsl.StoreId == storeId 
                        && cdsl.CustomerDeviceId == customerDeviceId)
            .OrderByDescending(cdsl => cdsl.CreatedTime)
            .ProjectTo<CustomerDeviceStatusLogResponse>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return items;
    }

    async Task ICustomerDeviceStatusLogRepository.AddAsync(CustomerDeviceStatusLog entity)
    {
        await base.AddAsync(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<CustomerDeviceStatusLog?> GetByIdAsync(int id)
    {
        return await _dbContext.CustomerDeviceStatusLogs
            .FirstOrDefaultAsync(cdsl => cdsl.Id == id && cdsl.DeletedTime == null);
    }
}
