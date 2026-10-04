using Advertisement.Application.Features.Colors.Commands;
using Advertisement.Application.Features.Colors.Dto;
using Advertisement.Application.Features.Colors.Queries;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[Authorize]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/Colors")]
public class ColorsController(ISender sender) : BaseController
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateColorDto dto)
    {
        var result = await sender.Send(new CreateColorCommand(dto));
        return base.OperationResult(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateColorDto dto)
    {
        var result = await sender.Send(new UpdateColorCommand(dto));
        return base.OperationResult(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await sender.Send(new DeleteColorCommand(id));
        return base.OperationResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> List()
    {
        var result = await sender.Send(new GetAllColorsQuery());
        return base.OperationResult(result);
    }
}
