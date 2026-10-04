using Advertisement.Application.Features.CaseType.Commands;
using Advertisement.Application.Features.CaseType.Dtos;
using Advertisement.Application.Features.CaseType.Queries;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[Authorize]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/CaseTypes")]
public class CaseTypesController(ISender sender) : BaseController
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCaseTypeDto dto)
    {
        var result = await sender.Send(new CreateCaseTypeCommand(dto));
        return base.OperationResult(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateCaseTypeDto dto)
    {
        var result = await sender.Send(new UpdateCaseTypeCommand(dto));
        return base.OperationResult(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await sender.Send(new DeleteCaseTypeCommand(id));
        return base.OperationResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] CaseTypePageParameters pageParameters)
    {
        var result = await sender.Send(new CaseTypeListQuery(pageParameters));
        return base.OperationResult(result);
    }
}
