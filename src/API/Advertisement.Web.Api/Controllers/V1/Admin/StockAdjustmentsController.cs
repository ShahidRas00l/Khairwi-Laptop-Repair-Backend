using Advertisement.Application.Features.StockAdjustments.Commands.Create;
using Advertisement.Application.Features.StockAdjustments.Dto;
using Advertisement.Application.Features.StockAdjustments.Queries.List;
using Advertisement.Domain.Enums;
using Advertisement.WebFramework.BaseController;
using Advertisement.WebFramework.Filters;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[Authorize]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/StockAdjustments")]
public class StockAdjustmentsController(ISender sender) : BaseController
{
    [RequirePermission(AppPermission.StockAdjustments, AppPermission.Inventory)]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStockAdjustmentCommand command)
    {
        var result = await sender.Send(command);
        return base.OperationResult(result);
    }

    [RequirePermission(AppPermission.StockAdjustments)]
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] StockAdjustmentPageParameters pageParameters)
    {
        var result = await sender.Send(new StockAdjustmentsListQuery(pageParameters));
        return base.OperationResult(result);
    }
}
