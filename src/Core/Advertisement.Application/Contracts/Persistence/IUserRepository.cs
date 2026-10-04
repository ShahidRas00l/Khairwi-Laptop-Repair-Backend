using Advertisement.Application.Features.Users.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Entities.User;

namespace Advertisement.Application.Contracts.Persistence;

public interface IUserRepository
{
    Task<PaginatedResponse<UserResponse>> GetAllAsync(int userId, UserPageParameters pageParameters);

    Task<User> GetByIdAsync(int id);

    Task UpdateAsync(User user);

    Task ReplaceUserRelesAsync(UserRole userRoles, int userId);
}
