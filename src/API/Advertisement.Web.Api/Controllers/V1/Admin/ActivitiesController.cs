using Advertisement.Application.Features.Activites.Dto;
using Advertisement.Application.Features.Activites.Queries.List;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[Authorize]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/Activities")]
public class ActivitiesController(ISender sender) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] ActivityListParameters parameters)
    {
        var result = await sender.Send(new ActivityListQuery(parameters));
        return base.OperationResult(result);
    }
}