using Advertisement.Application.Contracts.Persistence;
using Advertisement.Domain.Entities.User;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class UserPermissionRepository(ApplicationDbContext dbContext) : IUserPermissionRepository
{
    private readonly ApplicationDbContext _db = dbContext;

    public async Task<List<UserPermission>> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        return await _db.UserPermissions.Where(x => x.UserId == userId).AsNoTracking().ToListAsync(ct);
    }

    public async Task ReplaceAsync(int userId, IEnumerable<int> permissionIds, CancellationToken ct = default)
    {
        var existing = await _db.UserPermissions.Where(x => x.UserId == userId).ToListAsync(ct);
        if (existing.Count > 0)
        {
            _db.UserPermissions.RemoveRange(existing);
        }

        if (permissionIds is not null)
        {
            var newRows = permissionIds.Distinct().Select(pid => new UserPermission
            {
                UserId = userId,
                PermissionId = (Domain.Enums.AppPermission)pid
            });
            await _db.UserPermissions.AddRangeAsync(newRows, ct);
        }

        await _db.SaveChangesAsync(ct);
    }
}
