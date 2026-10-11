using Advertisement.Application.Contracts.Persistence;
using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class CurrencyRepository(ApplicationDbContext db) : ICurrencyRepository
{
    public async Task AddAsync(Currency currency)
    {
        await db.Currencies.AddAsync(currency);

        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Currency currency)
    {
        db.Currencies.Remove(currency);

        await db.SaveChangesAsync();
    }

    public Task<List<Currency>> GetAllAsync()
    {
        return db.Currencies
            .OrderBy(c => c.Code)
            .ToListAsync();
    }

    public Task<Currency> GetByIdAsync(int id)
    {
        return db.Currencies
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public Task<Currency> GetByCodeAsync(string code, int? excludeId = null)
    {
        return db.Currencies
            .FirstOrDefaultAsync(c => c.Code == code && (excludeId == null || c.Id != excludeId));
    }

    public async Task UpdateAsync(Currency currency)
    {
        db.Currencies.Update(currency);

        await db.SaveChangesAsync();
    }

    public Task<int> CountStoresUsingAsync(int currencyId)
    {
        return db.Stores
            .CountAsync(s => s.CurrencyId == currencyId);
    }
}
