using Advertisement.Application.Contracts.Persistence;
using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class BrandRepository(ApplicationDbContext db) : IBrandRepository
{
    public async Task AddAsync(Brand brand)
    {
        await db.Brands.AddAsync(brand);

        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Brand brand)
    {
        db.Brands.Remove(brand);

        await db.SaveChangesAsync();
    }

    public async Task<List<Brand>> GetAllAsync(int storeId)
    {
        return await db.Brands
            .Include(b => b.Products)
            .Where(b => b.StoreId == storeId)
            .ToListAsync();
    }

    public Task<Brand> GetByIdAsync(int id)
    {
        return db.Brands
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task UpdateAsync(Brand brand)
    {
        db.Brands.Update(brand);

        await db.SaveChangesAsync();
    }
}
