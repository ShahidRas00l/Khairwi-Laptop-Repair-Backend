using Advertisement.Application.Models.Common;
using Advertisement.Application.Models.Jwt;
using Mediator;

namespace Advertisement.Application.Features.Users.Commands.SocialLogin;

public record SocialLoginCommand(string Email, string Username) : IRequest<OperationResult<AccessToken>>
{

}
