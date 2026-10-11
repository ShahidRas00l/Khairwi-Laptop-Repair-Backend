using Advertisement.Application.Features.CustomerQueries;
using Advertisement.Application.Features.CustomerQueries.Dtos;
using Advertisement.Application.Features.EndUsers;
using Advertisement.Application.Features.QuickFixes;
using Advertisement.Application.Features.QuickFixes.Dtos;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[Authorize]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/EndUsers")]
public class EndUsersController(ISender sender) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] EndUserPageParameters pageParameters)
    {
        var result = await sender.Send(new EndUsersListQuery(pageParameters));
        return base.OperationResult(result);
    }
}

[Authorize]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/QuickFixes")]
public class QuickFixesController(ISender sender) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] QuickFixPageParameters pageParameters)
    {
        var result = await sender.Send(new QuickFixesListQuery(pageParameters));
        return base.OperationResult(result);
    }

    [HttpPatch("Assign")]
    public async Task<IActionResult> Assign([FromBody] AssignQuickFixCommand command)
    {
        var result = await sender.Send(command);
        return base.OperationResult(result);
    }

    [HttpPatch("ChangeStatus")]
    public async Task<IActionResult> ChangeStatus([FromBody] ChangeQuickFixStatusCommand command)
    {
        var result = await sender.Send(command);
        return base.OperationResult(result);
    }
}

[Authorize]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/CustomerQueries")]
public class CustomerQueriesController(ISender sender) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] CustomerQueryPageParameters pageParameters)
    {
        var result = await sender.Send(new CustomerQueriesListQuery(pageParameters));
        return base.OperationResult(result);
    }

    [HttpPatch("Reply")]
    public async Task<IActionResult> Reply([FromBody] ReplyCustomerQueryCommand command)
    {
        var result = await sender.Send(command);
        return base.OperationResult(result);
    }
}
