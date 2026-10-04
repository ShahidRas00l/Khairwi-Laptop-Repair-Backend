using Advertisement.Application.Features.Products.Commands.AddCases;
using Advertisement.Application.Features.Products.Commands.Create;
using Advertisement.Application.Features.Products.Commands.DefaultSettings;
using Advertisement.Application.Features.Products.Commands.Delete;
using Advertisement.Application.Features.Products.Commands.Update;
using Advertisement.Application.Features.Products.Dto;
using Advertisement.Application.Features.Products.Queries;
using Advertisement.Application.Features.Projects.Queries;
using Advertisement.Web.Api.Services;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[Authorize]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/Products")]
public class ProductsController(ISender sender) : BaseController
{

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] ProductsPageParameters projectsPageParameters)
    {
        var result = await sender.Send(new ProductsListQuery(projectsPageParameters));
        return base.OperationResult(result);
    }

    [HttpGet("SoldDevices")]
    public async Task<IActionResult> SoldDevices([FromQuery] ProductsPageParameters projectsPageParameters)
    {
        var result = await sender.Send(new SoldDevicesListQuery(projectsPageParameters));
        return base.OperationResult(result);
    }

    [AllowAnonymous]
    [HttpGet("SoldDevices/Export")]
    public async Task<IActionResult> SoldDevicesExport([FromQuery] ProductsPageParameters projectsPageParameters)
    {
        projectsPageParameters.IsExport = true;
        var result = await sender.Send(new SoldDevicesListQuery(projectsPageParameters));

        var stream = ExcelGenerator.GenerateProductsExcel(result.Result.Items);

        return File(stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "Products.xlsx");
    }

    [AllowAnonymous]
    [HttpGet("Export")]
    public async Task<IActionResult> Export([FromQuery] ProductsPageParameters projectsPageParameters)
    {
        var result = await sender.Send(new ProductsListQuery(projectsPageParameters));

        var stream = ExcelGenerator.GenerateProductsExcel(result.Result.Items);

        return File(stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "Products.xlsx");
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateProductDto model)
    {
        var query = await sender.Send(new CreateProductCommand(model));
        return base.OperationResult(query);
    }

    [HttpPost("CreateBulkCases")]
    public async Task<IActionResult> CreateBulkCases([FromBody] CreateBulkCasesCommand command)
    {
        var query = await sender.Send(command);
        return base.OperationResult(query);
    }

    [HttpPost("SetDefaultSalePrice")]
    public async Task<IActionResult> SetDefaultSalePrice([FromBody] SetDefaultProductSalePriceCommand command)
    {
        var result = await sender.Send(command);
        return base.OperationResult(result);
    }

    [HttpPost("HideDefault")]
    public async Task<IActionResult> HideDefault([FromBody] HideDefaultProductForStoreCommand command)
    {
        var result = await sender.Send(command);
        return base.OperationResult(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await sender.Send(new DeleteProductCommand(id));
        return base.OperationResult(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromForm] UpdateProductDto dto)
    {
        var result = await sender.Send(new UpdateProductCommand(dto));
        return base.OperationResult(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await sender.Send(new GetProductByIdQuery(id));
        return base.OperationResult(result);
    }
}
