using Advertisement.Application.Contracts.Persistence;
using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class CategoryRepository(ApplicationDbContext dbContext) : ICategoryRepository
{
    public async Task AddAsync(Category service)
    {
        await dbContext.Categories.AddAsync(service);

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(Category service)
    {
        dbContext.Categories.Remove(service);

        await dbContext.SaveChangesAsync();
    }

    public async Task<List<Category>> GetAllAsync(int storeId)
    {
        var includeDefaultData =
            storeId == 0 ||
            await dbContext.Stores
                .Where(s => s.Id == storeId && s.DeletedTime == null)
                .Select(s => s.ShowDefaultData)
                .FirstOrDefaultAsync();

        var baseQuery = dbContext.Categories
            .AsNoTracking()
            .Include(c => c.Products.Where(p =>
                p.DeletedTime == null &&
                (
                    storeId == 0
                        ? p.IsDefault
                        : includeDefaultData
                            ? (p.StoreId == storeId || p.IsDefault)
                            : p.StoreId == storeId
                )
            ));

        IQueryable<Category> filteredQuery;

        if (storeId == 0)
        {
            filteredQuery = baseQuery.Where(c => c.IsDefault);
        }
        else
        {
            filteredQuery = includeDefaultData
                ? baseQuery.Where(c => c.StoreId == storeId || c.IsDefault)
                : baseQuery.Where(c => c.StoreId == storeId);
        }

        var categories = await filteredQuery.ToListAsync();

        var defaultCategories = categories
            .Where(c => c.IsDefault)
            .OrderBy(c => c.SortNumber)
            .ToList();

        var nonDefaultCategories = categories
            .Where(c => !c.IsDefault)
            .ToList(); // no sorting applied

        return [.. defaultCategories, .. nonDefaultCategories];
    }
    public async Task<Category> GetByIdAsync(int id)
    {
        return await dbContext.Categories.FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<int> GetMaxDefaultSortNumberAsync()
    {
        var maxSortNumber = await dbContext.Categories
            .Where(c => c.IsDefault)
            .MaxAsync(c => (int?)c.SortNumber);

        return maxSortNumber ?? 0;
    }

    public async Task UpdateAsync(Category service)
    {
        dbContext.Categories.Update(service);

        await dbContext.SaveChangesAsync();
    }
}
