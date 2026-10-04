using Advertisement.Application.Contracts.Persistence;
using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class ModelRepository(ApplicationDbContext db) : IModelRepository
{
    public async Task<Model?> GetByIdAsync(int id)
        => await db.Models.FirstOrDefaultAsync(m => m.Id == id);

    public async Task<List<Model>> GetAllAsync()
        => await db.Models.OrderBy(m => m.Name).ToListAsync();

    public async Task CreateAsync(Model model)
    {
        await db.Models.AddAsync(model);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Model model)
    {
        db.Models.Update(model);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Model model)
    {
        db.Models.Remove(model);
        await db.SaveChangesAsync();
    }
}
