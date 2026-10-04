using Advertisement.Application.Features.CaseSeries.Commands;
using Advertisement.Application.Features.CaseSeries.Dtos;
using Advertisement.Application.Features.CaseSeries.Queries;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[Authorize]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/CaseSeries")]
public class CaseSeriesController(ISender sender) : BaseController
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCaseSeriesDto dto)
    {
        var result = await sender.Send(new CreateCaseSeriesCommand(dto));
        return base.OperationResult(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateCaseSeriesDto dto)
    {
        var result = await sender.Send(new UpdateCaseSeriesCommand(dto));
        return base.OperationResult(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await sender.Send(new DeleteCaseSeriesCommand(id));
        return base.OperationResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] CaseSeriesPageParameters pageParameters)
    {
        var result = await sender.Send(new CaseSeriesListQuery(pageParameters));
        return base.OperationResult(result);
    }
}
