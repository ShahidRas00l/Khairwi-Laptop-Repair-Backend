using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IColorRepository
{
    Task<Color?> GetByIdAsync(int id);
    Task<List<Color>> GetAllAsync();
    Task CreateAsync(Color color);
    Task UpdateAsync(Color color);
    Task DeleteAsync(Color color);
}
