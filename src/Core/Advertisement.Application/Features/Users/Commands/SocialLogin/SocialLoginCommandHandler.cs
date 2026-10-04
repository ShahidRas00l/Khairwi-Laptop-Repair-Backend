using Advertisement.Application.Contracts.Identity;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Users.Dto;
using Advertisement.Application.Models.Common;
using Advertisement.Application.Models.Jwt;
using Advertisement.Domain.Entities.User;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.Users.Commands.SocialLogin;

public class SocialLoginCommandHandler(IJwtService jwtService, IAppUserManager userManager, IMapper mapper) : IRequestHandler<SocialLoginCommand, OperationResult<AccessToken>>
{
    public async ValueTask<OperationResult<AccessToken>> Handle(SocialLoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserByEmail(request.Email);

        if (user is null)
        {
            user = new User
            {
                UserName = request.Username.Replace(" ", ""),
                Email = request.Email,
               
                PhoneNumberConfirmed = true,
                EmailConfirmed = true,
                PhoneNumber = "0343030300"
            };
            await userManager.CreateUserWithPasswordAsync(user, "AdsbroadTest@123445223");
        }
        await userManager.UpdateUserAsync(user);
        var token = await jwtService.GenerateAsync(user);
        token.User = mapper.Map<UserResponse>(user);
        return OperationResult<AccessToken>.SuccessResult(token);
    }
}
