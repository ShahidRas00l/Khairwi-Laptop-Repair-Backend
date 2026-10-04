using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.CustomerDevices.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using Advertisement.Infrastructure.Persistence.Repositories.Common;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

internal class CustomerDeviceRepository(ApplicationDbContext dbContext, IMapper mapper) : BaseAsyncRepository<CustomerDevice>(dbContext), ICustomerDeviceRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private readonly IMapper _mapper = mapper;

    public async Task<PaginatedResponse<CustomerDeviceResponse>> GetAllAsync(CustomerDevicePageParameters pageParameters)
    {
        var query = TableNoTracking
            .Include(cd => cd.Customer)
            .Where(cd => cd.DeletedTime == null && cd.StoreId == pageParameters.StoreId);

        // Search filter
        if (!string.IsNullOrEmpty(pageParameters.Search))
        {
            query = query.Where(cd => cd.Name.Contains(pageParameters.Search) ||
                                      cd.Model.Contains(pageParameters.Search) ||
                                      cd.Imei!.Contains(pageParameters.Search) ||
                                      cd.Customer.Name.Contains(pageParameters.Search) ||
                                      cd.Customer.PhoneNumber.Contains(pageParameters.Search));
        }

        // CustomerId filter
        if (pageParameters.CustomerId.HasValue)
        {
            query = query.Where(cd => cd.CustomerId == pageParameters.CustomerId.Value);
        }

        // Status filter
        if (pageParameters.Status.HasValue)
        {
            query = query.Where(cd => cd.Status == pageParameters.Status.Value);
        }

        // Priority filter
        if (pageParameters.Priority.HasValue)
        {
            query = query.Where(cd => cd.Priority == pageParameters.Priority.Value);
        }

        // DeviceType filter
        if (pageParameters.DeviceType.HasValue)
        {
            query = query.Where(cd => cd.DeviceType == pageParameters.DeviceType.Value);
        }

        // FromDate filter
        if (pageParameters.FromDate.HasValue)
        {
            var from = pageParameters.FromDate.Value.Date;
            query = query.Where(cd => cd.CreatedTime.Date >= from);
        }

        // ToDate filter
        if (pageParameters.ToDate.HasValue)
        {
            var to = pageParameters.ToDate.Value.Date;
            query = query.Where(cd => cd.CreatedTime.Date <= to);
        }

        var totalCount = query.Count();

        var orderedQuery = query.OrderByDescending(cd => cd.CreatedTime);

        List<CustomerDeviceResponse> items;

        if (pageParameters.IncludeAll)
        {
            items = await orderedQuery
                .ProjectTo<CustomerDeviceResponse>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }
        else
        {
            items = await orderedQuery
                .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
                .Take(pageParameters.PageSize)
                .ProjectTo<CustomerDeviceResponse>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        var response = new PaginatedResponse<CustomerDeviceResponse>(items, totalCount, pageParameters.PageNumber, pageParameters.PageSize);
        return response;
    }

    async Task ICustomerDeviceRepository.AddAsync(CustomerDevice entity)
    {
        await base.AddAsync(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<CustomerDevice?> GetByIdAsync(int id)
    {
        return await _dbContext.CustomerDevices
            .Include(cd => cd.Customer)
            .FirstOrDefaultAsync(cd => cd.Id == id && cd.DeletedTime == null);
    }

    public async Task UpdateAsync(CustomerDevice entity)
    {
        _dbContext.CustomerDevices.Update(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(CustomerDevice entity)
    {
        _dbContext.CustomerDevices.Remove(entity);
        await _dbContext.SaveChangesAsync();
    }
}
