using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IApplicationApkRepository
{
    Task<ApplicationApk?> GetByIdAsync(int id);
    Task<ApplicationApk?> GetLatestActiveApkAsync();
    Task<ApplicationApk?> GetByVersionCodeAsync(int versionCode);
    Task<List<ApplicationApk>> GetAllAsync(int pageNumber, int pageSize);
    Task<int> GetTotalCountAsync();
    Task CreateAsync(ApplicationApk apk);
    Task UpdateAsync(ApplicationApk apk);
    Task DeleteAsync(ApplicationApk apk);
}
