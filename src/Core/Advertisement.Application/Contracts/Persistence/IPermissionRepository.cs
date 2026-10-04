using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IPermissionRepository
{
    Task<List<Permission>> GetAllAsync(CancellationToken ct = default);
}
