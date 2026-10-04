using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Users.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Users.Queries.GetUsers;

internal class GetUsersQueryHandler(IUnitOfWork userManager, IIdentityService identityService) : IRequestHandler<GetUsersQuery, OperationResult<PaginatedResponse<UserResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<UserResponse>>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var userId = identityService.GetUserId();
        request.PageParameters.StoreId ??= identityService.GetStoreId();

        var result = await userManager.UserRepository.GetAllAsync(userId, request.PageParameters);

        return OperationResult<PaginatedResponse<UserResponse>>.SuccessResult(result);
    }
}