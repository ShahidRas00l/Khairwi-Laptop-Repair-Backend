using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Transactions.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class TransactionRepository(ApplicationDbContext dbContext, IMapper mapper) : ITransactionRepository
{
    public async Task AddAsync(Transaction transaction)
    {
        await dbContext.Transactions.AddAsync(transaction);
        await dbContext.SaveChangesAsync();
    }

    public async Task<PaginatedResponse<TransactionResponse>> GetListAsync(TransactionPageParameters pageParameters)
    {
        var query = dbContext.Transactions
             .Include(t => t.Supplier)
             .AsNoTracking()
             .Where(t => t.DeletedTime == null && t.StoreId == pageParameters.StoreId)
             .OrderByDescending(t => t.Date)
             .AsQueryable();

        if (!string.IsNullOrEmpty(pageParameters.Search))
        {
            query = query.Where(t => t.Description.Contains(pageParameters.Search) ||
                                     t.Supplier.Name.Contains(pageParameters.Search) ||
                                     t.ReferenceNumber.Contains(pageParameters.Search));
        }

        if (pageParameters.SupplierId.HasValue)
        {
            query = query.Where(t => t.SupplierId == pageParameters.SupplierId.Value);
        }

        if (pageParameters.Status.HasValue)
        {
            query = query.Where(t => t.Status == pageParameters.Status.Value);
        }

        if (pageParameters.Type.HasValue)
        {
            query = query.Where(t => t.Type == pageParameters.Type.Value);
        }

        if (pageParameters.FromDate.HasValue)
        {
            var from = pageParameters.FromDate.Value.Date;
            query = query.Where(c => c.Date.Date >= from);
        }

        if (pageParameters.ToDate.HasValue)
        {
            var to = pageParameters.ToDate.Value.Date;
            query = query.Where(c => c.Date.Date <= to);
        }

        var totalCount = await query.CountAsync();

        var transactions = await query
            .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
            .Take(pageParameters.PageSize)
            .ToListAsync();

        var mappedTransactions = mapper.Map<List<TransactionResponse>>(transactions);

        return new PaginatedResponse<TransactionResponse>
        (
           mappedTransactions,
           totalCount,
           pageParameters.PageNumber,
           pageParameters.PageSize
        );

    }


    public async Task<List<Transaction>> GetByDateFromAsync(DateTime fromDate, int storeId)
    {
        return await dbContext.Transactions
            .Where(t => t.Date >= fromDate && t.DeletedTime == null && t.StoreId == storeId)
            .ToListAsync();
    }

    public async Task<Transaction> GetByIdAsync(int id)
    {
        return await dbContext.Transactions
            .FirstOrDefaultAsync(t => t.DeletedTime == null && t.Id == id);
    }

    public async Task<Transaction?> GetDetailsByIdAsync(int id)
    {
        return await dbContext.Transactions
            .Include(t => t.Supplier)
            .FirstOrDefaultAsync(t => t.DeletedTime == null && t.Id == id);
    }

    public async Task UpdateAsync(Transaction transaction)
    {
        dbContext.Transactions.Update(transaction);
        await dbContext.SaveChangesAsync();
    }

    public Task<List<Transaction>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, int storeId)
    {
        return dbContext.Transactions
            .Include(t => t.Supplier)
            .Where(t => t.Date >= startDate && t.Date <= endDate && t.DeletedTime == null && t.StoreId == storeId)
            .ToListAsync();
    }
}