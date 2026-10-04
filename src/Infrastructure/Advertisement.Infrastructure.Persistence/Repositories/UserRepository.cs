using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Users.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities.User;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class UserRepository(ApplicationDbContext dbContext, IMapper mapper) : IUserRepository
{
    public async Task<PaginatedResponse<UserResponse>> GetAllAsync(int userId, UserPageParameters pageParameters)
    {
        // here i want to get users include UserRoles then Role also include Department, Search by FullName or Subtitle and check for status if not null
        var query = dbContext.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .Where(u => u.Id != userId && u.DeletedTime == null && u.StoreId == pageParameters.StoreId)
            .AsQueryable();

        if (!string.IsNullOrEmpty(pageParameters.Search))
        {
            query = query.Where(u => u.FullName.Contains(pageParameters.Search) || u.Email.Contains(pageParameters.Search));
        }

        if (pageParameters.Status.HasValue)
        {
            query = query.Where(u => u.Status == pageParameters.Status.Value);
        }

        var totalCount = await query.CountAsync();

        var users = await query
            .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
            .Take(pageParameters.PageSize)
            .ToListAsync();

        var userResponses = mapper.Map<List<UserResponse>>(users);

        return new PaginatedResponse<UserResponse>
        (
            userResponses,
            totalCount,
            pageParameters.PageNumber,
            pageParameters.PageSize
        );
    }

    public async Task<User> GetByIdAsync(int id)
    {
        return await dbContext.Users.FirstOrDefaultAsync(u => u.Id == id && u.DeletedTime == null);
    }

    public async Task ReplaceUserRelesAsync(UserRole userRoles, int userId)
    {
        var oldRoles = await dbContext.UserRoles.Where(ur => ur.UserId == userId).ToListAsync();

        dbContext.UserRoles.RemoveRange(oldRoles);

        dbContext.UserRoles.Add(userRoles);

        await dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(User user)
    {
        dbContext.Users.Update(user);

        await dbContext.SaveChangesAsync();
    }
}
