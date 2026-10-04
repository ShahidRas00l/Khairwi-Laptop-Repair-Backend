using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IBrandRepository
{
    Task AddAsync(Brand brand);

    Task UpdateAsync(Brand brand);

    Task<Brand> GetByIdAsync(int id);

    Task DeleteAsync(Brand brand);

    Task<List<Brand>> GetAllAsync(int storeId);
}
