using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IDefaultProductSettingRepository
{
    Task<DefaultProductSetting?> GetByStoreAndProductAsync(int storeId, int productId);
    Task<List<DefaultProductSetting>> GetByStoreAndProductIdsAsync(int storeId, List<int> productIds);
    Task AddAsync(DefaultProductSetting setting);
    Task UpdateAsync(DefaultProductSetting setting);
}
