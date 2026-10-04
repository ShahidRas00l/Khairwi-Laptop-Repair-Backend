using Advertisement.Application.Contracts.Persistence;
using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class ColorRepository(ApplicationDbContext db) : IColorRepository
{
    public async Task<Color?> GetByIdAsync(int id)
        => await db.Colors.FirstOrDefaultAsync(c => c.Id == id);

    public async Task<List<Color>> GetAllAsync()
        => await db.Colors.OrderBy(c => c.Name).ToListAsync();

    public async Task CreateAsync(Color color)
    {
        await db.Colors.AddAsync(color);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Color color)
    {
        db.Colors.Update(color);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Color color)
    {
        db.Colors.Remove(color);
        await db.SaveChangesAsync();
    }
}
