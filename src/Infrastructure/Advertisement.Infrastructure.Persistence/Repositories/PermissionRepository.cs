using Advertisement.Application.Contracts.Persistence;
using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class PermissionRepository(ApplicationDbContext db) : IPermissionRepository
{
    private readonly ApplicationDbContext _db = db;

    public Task<List<Permission>> GetAllAsync(CancellationToken ct = default)
    {
        return _db.Permissions.AsNoTracking().OrderBy(p => p.Id).ToListAsync(ct);
    }
}
