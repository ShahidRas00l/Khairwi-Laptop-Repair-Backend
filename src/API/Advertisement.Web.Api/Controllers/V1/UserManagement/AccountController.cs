using Advertisement.Application.Features.Users.Commands.Create;
using Advertisement.Application.Features.EndUsers.Commands;
using Advertisement.Application.Features.Users.Commands.RefreshUserTokenCommand;
using Advertisement.Application.Features.Users.Commands.RequestLogout;
using Advertisement.Application.Features.Users.Commands.SocialLogin;
using Advertisement.Application.Features.Users.Queries.GenerateUserToken;
using Advertisement.Application.Features.Users.Queries.TokenRequest;
using Advertisement.Application.Features.Users.Queries.VerifyOtp;
using Advertisement.WebFramework.BaseController;
using Advertisement.WebFramework.Swagger;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.UserManagement;

[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/Account")]
public class AccountController(IMediator mediator) : BaseController
{
    private readonly IMediator _mediator = mediator;

    [HttpPost("SignUp")]
    [Authorize]
    public async Task<IActionResult> CreateUser([FromForm] UserCreateCommand model)
    {
        var command = await _mediator.Send(model);
        if (!command.IsSuccess)
            return base.OperationResult(command);
        //var query = await _mediator.Send(new UserTokenRequestQuery(model.PhoneNumber));
        return base.OperationResult(command);
    }

    [HttpPost("CustomerSignUp")]
    public async Task<IActionResult> CustomerSignUp([FromBody] CustomerSignUpCommand command)
    {
        var result = await _mediator.Send(command);
        return base.OperationResult(result);
    }

    /// <summary>
    /// This method is used to send otp on phone number
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    [HttpPost("SendOtp")]
    public async Task<IActionResult> TokenRequest(UserTokenRequestQuery model)
    {
        var query = await _mediator.Send(model);

        return base.OperationResult(query);
    }

    [HttpPost("Login")]
    public async Task<IActionResult> ValidateUser(LoginQuery model)
    {
        var result = await _mediator.Send(model);

        return base.OperationResult(result);
    }

    [HttpPost("LoginByPinCode")]
    public async Task<IActionResult> LoginByPinCode(LoginByPinCodeQuery model)
    {
        var result = await _mediator.Send(model);

        return base.OperationResult(result);
    }

    [HttpPost("SocialLogin")]
    public async Task<IActionResult> SocialLogin(SocialLoginCommand model)
    {
        var result = await _mediator.Send(model);

        return base.OperationResult(result);
    }

    [HttpPost("VerifyOtp")]
    public async Task<IActionResult> VerifyOtp(VerifyOtpQuery model)
    {
        var result = await _mediator.Send(model);

        return base.OperationResult(result);
    }

    [HttpPost("RefreshToken")]
    [RequireTokenWithoutAuthorization]
    public async Task<IActionResult> RefreshUserToken(RefreshUserTokenCommand model)
    {
        var checkCurrentAccessTokenValidity = await HttpContext.AuthenticateAsync(JwtBearerDefaults.AuthenticationScheme);

        if (checkCurrentAccessTokenValidity.Succeeded)
            return BadRequest("Current access token is valid. No need to refresh");

        var newTokenResult = await _mediator.Send(model);

        return base.OperationResult(newTokenResult);
    }

    [HttpPost("Logout")]
    [Authorize]
    public async Task<IActionResult> RequestLogout()
    {
        var commandResult = await _mediator.Send(new RequestLogoutCommand(base.UserId));

        return base.OperationResult(commandResult);
    }
}