using Advertisement.Application.Contracts.Persistence;
using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

internal class DefaultProductSettingRepository(ApplicationDbContext dbContext) : IDefaultProductSettingRepository
{
    public Task<DefaultProductSetting?> GetByStoreAndProductAsync(int storeId, int productId)
    {
        return dbContext.DefaultProductSettings
            .FirstOrDefaultAsync(x => x.StoreId == storeId && x.ProductId == productId);
    }

    public Task<List<DefaultProductSetting>> GetByStoreAndProductIdsAsync(int storeId, List<int> productIds)
    {
        return dbContext.DefaultProductSettings
            .Where(x => x.StoreId == storeId && productIds.Contains(x.ProductId))
            .ToListAsync();
    }

    public async Task AddAsync(DefaultProductSetting setting)
    {
        await dbContext.DefaultProductSettings.AddAsync(setting);
        await dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(DefaultProductSetting setting)
    {
        dbContext.DefaultProductSettings.Update(setting);
        await dbContext.SaveChangesAsync();
    }
}
