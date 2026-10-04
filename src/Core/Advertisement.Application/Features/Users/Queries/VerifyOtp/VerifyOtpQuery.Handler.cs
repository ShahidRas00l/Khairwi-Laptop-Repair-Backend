using Advertisement.Application.Contracts.Identity;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Users.Queries.VerifyOtp;
using Advertisement.Application.Models.Common;
using Advertisement.Application.Models.Jwt;
using Advertisement.SharedKernel.Extensions;
using Mediator;

namespace Advertisement.Application.Features.Users.Queries.GenerateUserToken;

internal class VerifyOtpQueryHandler : IRequestHandler<VerifyOtpQuery, OperationResult<AccessToken>>
{
    private readonly IJwtService _jwtService;
    private readonly IAppUserManager _userManager;


    public VerifyOtpQueryHandler(IJwtService jwtService, IAppUserManager userManager)
    {
        _jwtService = jwtService;
        _userManager = userManager;
    }

    public async ValueTask<OperationResult<AccessToken>> Handle(VerifyOtpQuery request, CancellationToken cancellationToken)
    {
        var user = await _userManager.GetUserByCode(request.UserKey);

        if (user is null)
            return OperationResult<AccessToken>.FailureResult("ParkingOwner Not found");

        var result = user.PhoneNumberConfirmed ? await _userManager.VerifyUserCode(
            user, request.Code) : await _userManager.ChangePhoneNumber(user, user.PhoneNumber, request.Code);


        if (!result.Succeeded)
            return OperationResult<AccessToken>.FailureResult(result.Errors.StringifyIdentityResultErrors());

        await _userManager.UpdateUserAsync(user);

        var token = await _jwtService.GenerateAsync(user);

        return OperationResult<AccessToken>.SuccessResult(token);
    }
}