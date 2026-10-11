using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface ICurrencyRepository
{
    Task AddAsync(Currency currency);

    Task UpdateAsync(Currency currency);

    Task DeleteAsync(Currency currency);

    Task<Currency> GetByIdAsync(int id);

    Task<Currency> GetByCodeAsync(string code, int? excludeId = null);

    Task<List<Currency>> GetAllAsync();

    Task<int> CountStoresUsingAsync(int currencyId);
}
