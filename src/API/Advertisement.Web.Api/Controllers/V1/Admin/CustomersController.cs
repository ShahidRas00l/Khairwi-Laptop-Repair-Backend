using Advertisement.Application.Features.Customers.Commands;
using Advertisement.Application.Features.Customers.Dtos;
using Advertisement.Application.Features.Customers.Queries;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[Authorize]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/Customers")]
public class CustomersController(ISender sender) : BaseController
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomerDto dto)
    {
        var result = await sender.Send(new CreateCustomerCommand(dto));
        return base.OperationResult(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateCustomerDto dto)
    {
        var result = await sender.Send(new UpdateCustomerCommand(dto));
        return base.OperationResult(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await sender.Send(new DeleteCustomerCommand(id));
        return base.OperationResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] CustomerPageParameters pageParameters)
    {
        var result = await sender.Send(new CustomerListQuery(pageParameters));
        return base.OperationResult(result);
    }
}
