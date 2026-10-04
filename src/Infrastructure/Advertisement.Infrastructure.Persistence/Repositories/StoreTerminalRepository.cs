using Advertisement.Application.Contracts.Persistence;
using Advertisement.Domain.Entities;
using Advertisement.Infrastructure.Persistence.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

internal class StoreTerminalRepository(ApplicationDbContext dbContext) : BaseAsyncRepository<StoreTerminal>(dbContext), IStoreTerminalRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    async Task IStoreTerminalRepository.AddAsync(StoreTerminal terminal)
    {
        await base.AddAsync(terminal);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(StoreTerminal terminal)
    {
        _dbContext.StoreTerminals.Update(terminal);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(StoreTerminal terminal)
    {
        _dbContext.StoreTerminals.Remove(terminal);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<StoreTerminal?> GetByIdAsync(int id)
    {
        return await _dbContext.StoreTerminals
            .FirstOrDefaultAsync(t => t.Id == id && t.DeletedTime == null);
    }

    public async Task<StoreTerminal?> GetByDojoTerminalIdAsync(string dojoTerminalId)
    {
        return await _dbContext.StoreTerminals
            .FirstOrDefaultAsync(t => t.DojoTerminalId == dojoTerminalId && t.DeletedTime == null);
    }

    public async Task<List<StoreTerminal>> GetByStoreIdAsync(int storeId)
    {
        return await _dbContext.StoreTerminals
            .Where(t => t.StoreId == storeId && t.DeletedTime == null)
            .OrderByDescending(t => t.CreatedTime)
            .ToListAsync();
    }
}
