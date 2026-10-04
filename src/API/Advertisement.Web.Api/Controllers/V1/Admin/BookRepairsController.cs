using Advertisement.Application.Features.BookRepairs.Commands;
using Advertisement.Application.Features.BookRepairs.Dtos;
using Advertisement.Application.Features.BookRepairs.Queries;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[Authorize]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/BookRepairs")]
public class BookRepairsController(ISender sender) : BaseController
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookRepairDto dto)
    {
        var result = await sender.Send(new CreateBookRepairCommand(dto));
        return base.OperationResult(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateBookRepairDto dto)
    {
        var result = await sender.Send(new UpdateBookRepairCommand(dto));
        return base.OperationResult(result);
    }

    [HttpPatch("ChangeStatus")]
    public async Task<IActionResult> ChangeStatus([FromBody] ChangeBookRepairStatusCommand command)
    {
        var result = await sender.Send(command);
        return base.OperationResult(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await sender.Send(new DeleteBookRepairCommand(id));
        return base.OperationResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] BookRepairPageParameters pageParameters)
    {
        var result = await sender.Send(new BookRepairsListQuery(pageParameters));
        return base.OperationResult(result);
    }
}
