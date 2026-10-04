using Advertisement.Application.Features.ProductVariants.Commands;
using Advertisement.Application.Features.ProductVariants.Queries;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[Authorize]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/ProductVariants")]
public class ProductVariantsController(ISender sender) : BaseController
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Dto.CreateProductVariantsRequest request)
    {
        var result = await sender.Send(new CreateProductVariantsCommand(request.ProductId, request.Variants));
        return base.OperationResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] int productId)
    {
        var result = await sender.Send(new ListProductVariantsQuery(productId));
        return base.OperationResult(result);
    }
}
