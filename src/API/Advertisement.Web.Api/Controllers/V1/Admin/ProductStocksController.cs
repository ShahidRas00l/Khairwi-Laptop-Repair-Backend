using Advertisement.Application.Features.ProductStocks.Commands.Create;
using Advertisement.Application.Features.ProductStocks.Queries;
using Advertisement.Application.Models.Common;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[Authorize]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/ProductStocks")]
public class ProductStocksController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("variant-stocks")]
    public async Task<IActionResult> GetVariantStocks([FromQuery] int productId, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetProductVariantStocksQuery(productId), cancellationToken);
        return Ok(result);
    }

    [HttpGet("batches-with-variant")]
    public async Task<IActionResult> GetBatchesWithVariant([FromQuery] int productId, [FromQuery] int? variantId = null, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetProductStockBatchesWithVariantQuery(productId, variantId), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<OperationResult<bool>>> CreateProductStock(
        [FromBody] CreateProductStockCommand command,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsSuccess)
            return Ok(result);

        return BadRequest(result);
    }

    [HttpPost("add-cases")]
    public async Task<ActionResult<OperationResult<bool>>> AddCasesProductStock(
        [FromBody] Application.Features.ProductStocks.Commands.AddCasesProductStockCommand command,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(command, cancellationToken);
        if (result.IsSuccess)
            return Ok(result);
        return BadRequest(result);
    }
}