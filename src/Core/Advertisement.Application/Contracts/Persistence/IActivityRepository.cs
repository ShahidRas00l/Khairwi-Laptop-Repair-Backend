using Advertisement.Application.Features.Activites.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IActivityRepository
{
    Task AddAsync(Activity activity);
    Task<PaginatedResponse<ActivityResponse>> GetListAsync(ActivityListParameters listParameters);
    Task<List<Activity>> GetRecentActivitiesAsync(int count = 20);
}