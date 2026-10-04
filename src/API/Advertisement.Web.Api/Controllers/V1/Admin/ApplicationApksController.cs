using Advertisement.Application.Common;
using Advertisement.Application.Features.ApplicationApks.Commands.Delete;
using Advertisement.Application.Features.ApplicationApks.Commands.UpdateVersion;
using Advertisement.Application.Features.ApplicationApks.Commands.Upload;
using Advertisement.Application.Features.ApplicationApks.Dto;
using Advertisement.Application.Features.ApplicationApks.Queries.CheckUpdate;
using Advertisement.Application.Features.ApplicationApks.Queries.List;
using Advertisement.Application.Models.ApiResult;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[Authorize]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/ApplicationApks")]
public class ApplicationApksController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [AllowAnonymous]
    [HttpPost("upload")]
    [RequestSizeLimit(536870912)] // 512 MB
    [RequestFormLimits(MultipartBodyLengthLimit = 536870912)]
    public async Task<IActionResult> UploadApk(
        [FromForm] CreateApplicationApkDto dto,
        CancellationToken cancellationToken = default)
    {
        var command = new UploadApplicationApkCommand(dto);
        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsSuccess)
            return Ok(result);

        return BadRequest(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteApk(int id, CancellationToken cancellationToken = default)
    {
        var command = new DeleteApplicationApkCommand(id);
        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsSuccess)
            return Ok(result);

        return BadRequest(result);
    }

    [HttpPut("update-version")]
    public async Task<IActionResult> UpdateVersion(
        [FromBody] UpdateApplicationApkVersionDto dto,
        CancellationToken cancellationToken = default)
    {
        var command = new UpdateApplicationApkVersionCommand(dto);
        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsSuccess)
            return Ok(result);

        return BadRequest(result);
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<ApplicationApkListResponse>>> ListApks(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var pageParams = new PageParameters { PageNumber = pageNumber, PageSize = pageSize };
        var query = new ListApplicationApksQuery(pageParams);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpPost("check-update")]
    [AllowAnonymous]
    public async Task<ActionResult<CheckUpdateResponse>> CheckUpdate(
        [FromBody] CheckUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = new CheckUpdateQuery(request.CurrentVersionCode);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }
}
