using Advertisement.Application.Features.Transactions.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface ITransactionRepository
{
    Task AddAsync(Transaction transaction);

    Task<PaginatedResponse<TransactionResponse>> GetListAsync(TransactionPageParameters pageParameters);

    Task<List<Transaction>> GetByDateFromAsync(DateTime fromDate, int storeId);

    Task<Transaction> GetByIdAsync(int id);
    Task<Transaction?> GetDetailsByIdAsync(int id);

    Task UpdateAsync(Transaction transaction);

    Task<List<Transaction>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, int storeId);
}
