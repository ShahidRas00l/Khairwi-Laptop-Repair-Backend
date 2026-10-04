using Advertisement.Application.Features.Suppliers.Commands.Create;
using Advertisement.Application.Features.Suppliers.Commands.Delete;
using Advertisement.Application.Features.Suppliers.Commands.Update;
using Advertisement.Application.Features.Suppliers.Dtos;
using Advertisement.Application.Features.Suppliers.Queries.GetById;
using Advertisement.Application.Features.Suppliers.Queries.List;
using Advertisement.Application.Features.Suppliers.Queries.Lookup;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[Authorize]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/Suppliers")]
public class SuppliersController(ISender sender) : BaseController
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSupplierCommand model)
    {
        var query = await sender.Send(model);

        return base.OperationResult(query);
    }


    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateSupplierCommand model)
    {
        var query = await sender.Send(model);

        return base.OperationResult(query);
    }


    [HttpGet]
    public async Task<IActionResult> List([FromQuery] SupplierPageParameters clientsPageParameters)
    {
        var result = await sender.Send(new SuppliersListQuery(clientsPageParameters));

        return base.OperationResult(result);
    }


    [HttpGet("Lookup")]
    public async Task<IActionResult> Lookup()
    {
        var result = await sender.Send(new SupplierLookupQuery());
        return base.OperationResult(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await sender.Send(new DeleteSupplierCommand(id));
        return base.OperationResult(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await sender.Send(new GetSupplierByIdQuery(id));
        return base.OperationResult(result);
    }
}
