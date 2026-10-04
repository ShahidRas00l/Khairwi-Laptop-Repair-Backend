using Advertisement.Application.Contracts.Identity;
using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Users.Dto;
using Advertisement.Application.Models.Common;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.Users.Queries.Get
{
    public class GetUserProfileQueryHandler(IAppUserManager appUserManager, IIdentityService identityService, IMapper mapper) : IRequestHandler<GetUserProfileQuery, OperationResult<UserResponse>>
    {
        public async ValueTask<OperationResult<UserResponse>> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
        {
            var userId = identityService.GetUserId();
            var user = await appUserManager.GetUserByIdAsync(userId);
            if (user == null)
            {
                return OperationResult<UserResponse>.FailureResult("User not found");
            }
            var res = mapper.Map<UserResponse>(user);


            return OperationResult<UserResponse>.SuccessResult(res);
        }
    }
}
