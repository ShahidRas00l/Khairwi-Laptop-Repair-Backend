using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface ICategoryRepository
{
    Task AddAsync(Category brand);

    Task UpdateAsync(Category brand);

    Task<Category> GetByIdAsync(int id);

    Task DeleteAsync(Category brand);

    Task<List<Category>> GetAllAsync(int storeId);

    Task<int> GetMaxDefaultSortNumberAsync();
}
