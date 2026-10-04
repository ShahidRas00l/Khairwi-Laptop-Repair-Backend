using Advertisement.Application.Features.Users.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Users.Queries.GetUsers;

public record GetUsersQuery(UserPageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<UserResponse>>>;