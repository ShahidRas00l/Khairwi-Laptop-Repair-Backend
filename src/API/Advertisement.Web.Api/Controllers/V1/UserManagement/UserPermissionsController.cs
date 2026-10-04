using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.UserPermissions.Commands.Replace;
using Advertisement.Application.Features.UserPermissions.Queries.GetAllForUser;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.UserManagement;

[ApiVersion("1")]
[ApiController]
[Authorize]
[Route("api/v{version:apiVersion}/UserPermissions")]
public class UserPermissionsController(IMediator mediator, IIdentityService identityService) : BaseController
{
    private readonly IMediator _mediator = mediator;

    // GET: api/v1/UserPermissions?userId=123
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? userId)
    {
        var result = await _mediator.Send(new GetAllPermissionsForUserQuery { UserId = userId.HasValue ? userId.Value : identityService.GetUserId() });
        return Ok(result);
    }

    // POST: api/v1/UserPermissions
    [HttpPost]
    public async Task<IActionResult> Replace([FromBody] ReplaceUserPermissionsCommand command)
    {
        var result = await _mediator.Send(command);
        return result ? Ok() : BadRequest();
    }
}
