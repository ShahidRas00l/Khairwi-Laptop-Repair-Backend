using Advertisement.Application.Features.Roles.Queries.Lookup;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[ApiVersion("1")]
[ApiController]
[Authorize]
[Route("api/v{version:apiVersion}/Roles")]
public class RolesController(ISender sender) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> Lookup()
    {
        var query = new RolesLookupQuery();

        var result = await sender.Send(query);

        return base.OperationResult(result);
    }
}
