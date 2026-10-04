using Advertisement.Application.Contracts.Persistence;
using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class ApplicationApkRepository(ApplicationDbContext db) : IApplicationApkRepository
{
    public async Task<ApplicationApk?> GetByIdAsync(int id)
        => await db.ApplicationApks.FirstOrDefaultAsync(a => a.Id == id);

    public async Task<ApplicationApk?> GetLatestActiveApkAsync()
        => await db.ApplicationApks
            .Where(a => a.IsActive)
            .OrderByDescending(a => a.VersionCode)
            .FirstOrDefaultAsync();

    public async Task<ApplicationApk?> GetByVersionCodeAsync(int versionCode)
        => await db.ApplicationApks.FirstOrDefaultAsync(a => a.VersionCode == versionCode);

    public async Task<List<ApplicationApk>> GetAllAsync(int pageNumber, int pageSize)
    {
        var skip = (pageNumber - 1) * pageSize;
        return await db.ApplicationApks
            .OrderByDescending(a => a.VersionCode)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> GetTotalCountAsync()
        => await db.ApplicationApks.CountAsync();

    public async Task CreateAsync(ApplicationApk apk)
    {
        await db.ApplicationApks.AddAsync(apk);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(ApplicationApk apk)
    {
        db.ApplicationApks.Update(apk);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(ApplicationApk apk)
    {
        db.ApplicationApks.Remove(apk);
        await db.SaveChangesAsync();
    }
}
