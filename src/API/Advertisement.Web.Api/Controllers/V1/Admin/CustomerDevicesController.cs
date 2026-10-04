using Advertisement.Application.Features.CustomerDevices.Commands;
using Advertisement.Application.Features.CustomerDevices.Dtos;
using Advertisement.Application.Features.CustomerDevices.Queries;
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
[Route("api/v{version:apiVersion}/CustomerDevices")]
public class CustomerDevicesController(ISender sender) : BaseController
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomerDeviceDto dto)
    {
        var result = await sender.Send(new CreateCustomerDeviceCommand(dto));
        return base.OperationResult(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateCustomerDeviceDto dto)
    {
        var result = await sender.Send(new UpdateCustomerDeviceCommand(dto));
        return base.OperationResult(result);
    }

    [HttpPut("UpdateStatus")]
    public async Task<IActionResult> UpdateStatus([FromBody] UpdateCustomerDeviceStatusDto dto)
    {
        var result = await sender.Send(new UpdateCustomerDeviceStatusCommand(dto));
        return base.OperationResult(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await sender.Send(new DeleteCustomerDeviceCommand(id));
        return base.OperationResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] CustomerDevicePageParameters pageParameters)
    {
        var result = await sender.Send(new CustomerDeviceListQuery(pageParameters));
        return base.OperationResult(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await sender.Send(new GetCustomerDeviceByIdQuery(id));
        return base.OperationResult(result);
    }

    [HttpGet("{customerDeviceId}/StatusLogs")]
    public async Task<IActionResult> GetStatusLogs(int customerDeviceId)
    {
        var result = await sender.Send(new GetCustomerDeviceStatusLogsQuery(customerDeviceId));
        return base.OperationResult(result);
    }

    [AllowAnonymous]
    [HttpGet("Export")]
    public async Task<IActionResult> Export([FromQuery] CustomerDevicePageParameters pageParameters)
    {
        pageParameters = pageParameters with { IncludeAll = true };

        var result = await sender.Send(new CustomerDeviceListQuery(pageParameters));

        var stream = ExcelGenerator.GenerateCustomerDevicesExcel(result.Result.Items);

        return File(stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "CustomerDevices.xlsx");
    }
}
