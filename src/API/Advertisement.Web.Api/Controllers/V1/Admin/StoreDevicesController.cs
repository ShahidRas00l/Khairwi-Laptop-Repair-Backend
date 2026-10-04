using Advertisement.Application.Features.StoreDevices.Commands;
using Advertisement.Application.Features.StoreDevices.Dtos;
using Advertisement.Application.Features.StoreDevices.Queries;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[Authorize]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/StoreDevices")]
public class StoreDevicesController(ISender sender) : BaseController
{
    [AllowAnonymous]
    [HttpPost("Register")]
    public async Task<IActionResult> Register([FromBody] RegisterStoreDeviceDto dto)
    {
        var result = await sender.Send(new RegisterStoreDeviceCommand(dto));
        return base.OperationResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] StoreDevicePageParameters pageParameters)
    {
        var result = await sender.Send(new StoreDeviceListQuery(pageParameters));
        return base.OperationResult(result);
    }

    [HttpPut("Assign")]
    public async Task<IActionResult> Assign([FromBody] AssignStoreDeviceDto dto)
    {
        var result = await sender.Send(new AssignStoreDeviceCommand(dto));
        return base.OperationResult(result);
    }
}