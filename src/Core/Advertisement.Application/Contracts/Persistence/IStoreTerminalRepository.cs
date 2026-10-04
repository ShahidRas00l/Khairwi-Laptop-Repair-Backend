using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IStoreTerminalRepository
{
    Task AddAsync(StoreTerminal terminal);
    Task UpdateAsync(StoreTerminal terminal);
    Task DeleteAsync(StoreTerminal terminal);
    Task<StoreTerminal?> GetByIdAsync(int id);
    Task<StoreTerminal?> GetByDojoTerminalIdAsync(string dojoTerminalId);
    Task<List<StoreTerminal>> GetByStoreIdAsync(int storeId);
}
