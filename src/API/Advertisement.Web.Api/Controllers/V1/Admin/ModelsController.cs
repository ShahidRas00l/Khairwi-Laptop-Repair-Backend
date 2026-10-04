using Advertisement.Application.Features.Models.Commands;
using Advertisement.Application.Features.Models.Dto;
using Advertisement.Application.Features.Models.Queries;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[Authorize]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/Models")]
public class ModelsController(ISender sender) : BaseController
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateModelDto dto)
    {
        var result = await sender.Send(new CreateModelCommand(dto));
        return base.OperationResult(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateModelDto dto)
    {
        var result = await sender.Send(new UpdateModelCommand(dto));
        return base.OperationResult(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await sender.Send(new DeleteModelCommand(id));
        return base.OperationResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> List()
    {
        var result = await sender.Send(new GetAllModelsQuery());
        return base.OperationResult(result);
    }
}
