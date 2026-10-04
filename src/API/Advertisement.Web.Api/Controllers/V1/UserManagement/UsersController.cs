using Advertisement.Application.Features.Users.Commands.Create;
using Advertisement.Application.Features.Users.Commands.Delete;
using Advertisement.Application.Features.Users.Commands.Update;
using Advertisement.Application.Features.Users.Dto;
using Advertisement.Application.Features.Users.Queries.Get;
using Advertisement.Application.Features.Users.Queries.GetUsers;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.UserManagement;

[ApiVersion("1")]
[ApiController]
[Authorize]
[Route("api/v{version:apiVersion}/Users")]
public class UsersController(IMediator mediator) : BaseController
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("Profile")]
    public async Task<IActionResult> Profile()
    {
        var result = await _mediator.Send(new GetUserProfileQuery());
        return base.OperationResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] UserPageParameters pageParameters)
    {
        var result = await _mediator.Send(new GetUsersQuery(pageParameters));

        return base.OperationResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromForm] UserCreateCommand model)
    {
        var command = await _mediator.Send(model);
        if (!command.IsSuccess)
            return base.OperationResult(command);

        return base.OperationResult(command);
    }


    [HttpPut]
    public async Task<IActionResult> Update(int id, [FromForm] UserUpdateCommand command)
    {
        var result = await _mediator.Send(command);
        return base.OperationResult(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteUserCommand(id));
        return base.OperationResult(result);
    }
}
