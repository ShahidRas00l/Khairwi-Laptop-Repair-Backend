using Advertisement.Application.Features.PaidOut.Commands.Create;
using Advertisement.Application.Features.PaidOut.Commands.Delete;
using Advertisement.Application.Features.PaidOut.Commands.Update;
using Advertisement.Application.Features.PaidOut.Dto;
using Advertisement.Application.Features.PaidOut.Queries.List;
using Advertisement.Domain.Enums;
using Advertisement.WebFramework.BaseController;
using Advertisement.WebFramework.Filters;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[Authorize]
[RequirePermission(AppPermission.PaidOuts)]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/PaidOuts")]
public class PaidOutsController(ISender sender) : BaseController
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePaidOutCommand command)
    {
        var result = await sender.Send(command);
        return base.OperationResult(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdatePaidOutCommand command)
    {
        var result = await sender.Send(command);
        return base.OperationResult(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await sender.Send(new DeletePaidOutCommand(id));
        return base.OperationResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] PaidOutSearchParameters searchParameters)
    {
        var result = await sender.Send(new PaidOutListQuery(searchParameters));

        return base.OperationResult(result);
    }
}
