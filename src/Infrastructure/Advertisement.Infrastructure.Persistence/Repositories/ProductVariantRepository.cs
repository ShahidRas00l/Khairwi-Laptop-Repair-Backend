using Advertisement.Application.Contracts.Persistence;
using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class ProductVariantRepository(ApplicationDbContext db) : IProductVariantRepository
{
    public async Task<List<ProductVariant>> GetByProductIdAsync(int productId)
        => await db.ProductVariants
            .Include(v => v.Color)
            .Include(v => v.Model)
            .Where(v => v.ProductId == productId)
            .ToListAsync();

    public async Task<ProductVariant?> GetByProductColorModelAsync(int productId, int colorId, int modelId)
        => await db.ProductVariants.FirstOrDefaultAsync(v => v.ProductId == productId && v.ColorId == colorId && v.ModelId == modelId);

    public async Task AddRangeAsync(IEnumerable<ProductVariant> variants)
    {
        await db.ProductVariants.AddRangeAsync(variants);
        await db.SaveChangesAsync();
    }

    public async Task<List<ProductVariant>> GetByIdsAsync(IEnumerable<int> ids)
        => await db.ProductVariants
            .Include(v => v.Color)
            .Include(v => v.Model)
            .Where(v => ids.Contains(v.Id))
            .ToListAsync();
}
