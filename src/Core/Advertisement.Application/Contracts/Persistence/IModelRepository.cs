using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IModelRepository
{
    Task<Model?> GetByIdAsync(int id);
    Task<List<Model>> GetAllAsync();
    Task CreateAsync(Model model);
    Task UpdateAsync(Model model);
    Task DeleteAsync(Model model);
}
