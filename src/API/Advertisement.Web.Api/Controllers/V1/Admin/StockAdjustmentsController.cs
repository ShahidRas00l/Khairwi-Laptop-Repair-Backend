using Advertisement.Application.Features.StockAdjustments.Commands.Create;
using Advertisement.Application.Features.StockAdjustments.Dto;
using Advertisement.Application.Features.StockAdjustments.Queries.List;
using Advertisement.WebFramework.BaseController;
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
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStockAdjustmentCommand command)
    {
        var result = await sender.Send(command);
        return base.OperationResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] StockAdjustmentPageParameters pageParameters)
    {
        var result = await sender.Send(new StockAdjustmentsListQuery(pageParameters));
        return base.OperationResult(result);
    }
}
