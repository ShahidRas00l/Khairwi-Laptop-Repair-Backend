using Advertisement.Application.Features.Returns.Commands.Create;
using Advertisement.Application.Features.Returns.Dto;
using Advertisement.Application.Features.Returns.Queries.Get;
using Advertisement.Application.Features.Returns.Queries.List;
using Advertisement.Domain.Enums;
using Advertisement.WebFramework.BaseController;
using Advertisement.WebFramework.Filters;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[ApiVersion("1")]
[ApiController]
[Authorize]
[Route("api/v{version:apiVersion}/Returns")]
public class ReturnsController(IMediator mediator) : BaseController
{
    [RequirePermission(AppPermission.Returns, AppPermission.Sales)]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReturnCommand command)
    {
        var result = await mediator.Send(command);

        return base.OperationResult(result);
    }

    [RequirePermission(AppPermission.Returns)]
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] ReturnsListPageParameters pageParameters)
    {
        var result = await mediator.Send(new ReturnsListQuery(pageParameters));

        return base.OperationResult(result);
    }

    [RequirePermission(AppPermission.Returns, AppPermission.Sales)]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetDetails(int id)
    {
        var result = await mediator.Send(new GetReturnQuery(id));

        return base.OperationResult(result);
    }
}
