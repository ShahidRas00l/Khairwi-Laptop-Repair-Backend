using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Customers.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using Advertisement.Infrastructure.Persistence.Repositories.Common;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

internal class CustomerRepository(ApplicationDbContext dbContext, IMapper mapper) : BaseAsyncRepository<Customer>(dbContext), ICustomerRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<PaginatedResponse<CustomerResponse>> GetAllAsync(CustomerPageParameters pageParameters)
    {
        var query = TableNoTracking.Where(c => c.DeletedTime == null && c.StoreId == pageParameters.StoreId);
        if (!string.IsNullOrEmpty(pageParameters.Search))
        {
            query = query.Where(c => c.Name.Contains(pageParameters.Search) || 
                                      c.PhoneNumber.Contains(pageParameters.Search) || 
                                      c.Email.Contains(pageParameters.Search));
        }
        var totalCount = query.Count();
        var items = await query
            .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
            .Take(pageParameters.PageSize)
            .ToListAsync();
        var response = new PaginatedResponse<CustomerResponse>(mapper.Map<List<CustomerResponse>>(items), totalCount, pageParameters.PageNumber, pageParameters.PageSize);
        return response;
    }

    async Task ICustomerRepository.AddAsync(Customer entity)
    {
        await base.AddAsync(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await _dbContext.Customers
            .FirstOrDefaultAsync(c => c.Id == id && c.DeletedTime == null);
    }

    public async Task<Customer?> GetByUserIdAsync(int userId)
    {
        return await _dbContext.Customers
            .FirstOrDefaultAsync(c => c.UserId == userId && c.DeletedTime == null);
    }

    public async Task UpdateAsync(Customer entity)
    {
        _dbContext.Customers.Update(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(Customer entity)
    {
        _dbContext.Customers.Remove(entity);
        await _dbContext.SaveChangesAsync();
    }
}
