using Advertisement.Application.Features.DeviceLogs.Dto;
using Advertisement.Application.Features.DeviceLogs.Queries.GetDeviceLogs;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Enums;
using Advertisement.WebFramework.Filters;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;
 
[Authorize]
[RequirePermission(AppPermission.DeviceLogs)]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/DeviceLogs")]
public class DeviceLogsController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<OperationResult<PaginatedResponse<DeviceLogResponse>>>> GetDeviceLogs(
        [FromQuery] DeviceLogPageParameters parameters,
        CancellationToken cancellationToken = default)
    {
        var query = new GetDeviceLogsQuery { Parameters = parameters };
        var result = await _mediator.Send(query, cancellationToken);
        
        if (result.IsSuccess)
            return Ok(result);
            
        return BadRequest(result);
    }

    [HttpGet("device/{deviceId}")]
    public async Task<ActionResult<OperationResult<PaginatedResponse<DeviceLogResponse>>>> GetDeviceLogsByDeviceId(
        int deviceId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var parameters = new DeviceLogPageParameters 
        { 
            DeviceId = deviceId, 
            PageNumber = pageNumber, 
            PageSize = pageSize 
        };
        
        var query = new GetDeviceLogsQuery { Parameters = parameters };
        var result = await _mediator.Send(query, cancellationToken);
        
        if (result.IsSuccess)
            return Ok(result);
            
        return BadRequest(result);
    }
}