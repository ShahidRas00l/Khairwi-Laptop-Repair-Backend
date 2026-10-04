using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IProductVariantRepository
{
    Task<List<ProductVariant>> GetByProductIdAsync(int productId);
    Task<ProductVariant?> GetByProductColorModelAsync(int productId, int colorId, int modelId);
    Task AddRangeAsync(IEnumerable<ProductVariant> variants);
    Task<List<ProductVariant>> GetByIdsAsync(IEnumerable<int> ids);
}
