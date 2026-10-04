using Advertisement.Application.Features.Transactions.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface ITransactionCategoryRepository
{
    Task<List<TransactionCategory>> GetAllAsync();

}
