using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Activites.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class ActivityRepository(ApplicationDbContext dbContext, AutoMapper.IMapper mapper) : IActivityRepository
{
    public async Task AddAsync(Activity activity)
    {
        await dbContext.Activities.AddAsync(activity);
        await dbContext.SaveChangesAsync();
    }

    public async Task<PaginatedResponse<ActivityResponse>> GetListAsync(ActivityListParameters listParameters)
    {
        var query = dbContext.Activities.AsQueryable();

        if (!string.IsNullOrEmpty(listParameters.Search))
        {
            query = query.Where(a => a.Title.Contains(listParameters.Search) || a.Description.Contains(listParameters.Search));
        }

        var totalRecords = await query.CountAsync();

        var activities = await query
            .OrderByDescending(i => i.CreatedTime)
            .Skip((listParameters.PageNumber - 1) * listParameters.PageSize)
            .Take(listParameters.PageSize)
            .ToListAsync();

        var mappedResponse = mapper.Map<List<ActivityResponse>>(activities);

        return new PaginatedResponse<ActivityResponse>
        (
          mappedResponse,
          totalRecords,
          listParameters.PageNumber,
          listParameters.PageSize
        );

    }

    public async Task<List<Activity>> GetRecentActivitiesAsync(int count = 20)
    {
        return await dbContext.Activities
            .OrderByDescending(a => a.CreatedTime)
            .Take(count)
            .ToListAsync();
    }
}