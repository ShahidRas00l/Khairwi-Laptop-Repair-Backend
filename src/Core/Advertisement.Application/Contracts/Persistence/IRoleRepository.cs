using Advertisement.Domain.Entities.User;

namespace Advertisement.Application.Contracts.Persistence;

public interface IRoleRepository
{
    Task<List<Role>> GetAllAsync();
}
