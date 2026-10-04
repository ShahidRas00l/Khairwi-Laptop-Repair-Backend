using Advertisement.Application.Contracts.Persistence;
using Advertisement.Domain.Entities.User;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class RoleRepository(ApplicationDbContext db) : IRoleRepository
{
    public async Task<List<Role>> GetAllAsync()
    {
        return await db.Roles.ToListAsync();
    }
}
