using Advertisement.Domain.Entities.User;

namespace Advertisement.Application.Contracts.Persistence;

public interface IUserPermissionRepository
{
    Task<List<UserPermission>> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task ReplaceAsync(int userId, IEnumerable<int> permissionIds, CancellationToken ct = default);
}
