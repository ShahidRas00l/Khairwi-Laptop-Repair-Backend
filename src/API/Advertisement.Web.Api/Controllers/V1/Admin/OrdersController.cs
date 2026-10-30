using Advertisement.Application.Features.Orders.Commands.ChangePaymentMethod;
using Advertisement.Application.Features.Orders.Commands.Create;
using Advertisement.Application.Features.Orders.Commands.Delete;
using Advertisement.Application.Features.Orders.Commands.Update;
using Advertisement.Application.Features.Orders.Dto;
using Advertisement.Application.Features.Orders.Queries.Get;
using Advertisement.Application.Features.Orders.Queries.GetPaymentMethodLogs;
using Advertisement.Application.Features.Orders.Queries.List;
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
[Route("api/v{version:apiVersion}/Orders")]
public class OrdersController(ISender sender) : BaseController
{
    [RequirePermission(AppPermission.Sales, AppPermission.OrderLogs, AppPermission.Dashboard)]
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] OrdersListPageParameters pageParameters)
    {
        var result = await sender.Send(new OrdersListQuery(pageParameters));
        return base.OperationResult(result);
    }

    [RequirePermission(AppPermission.Sales)]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderCommand command)
    {
        var result = await sender.Send(command);
        return base.OperationResult(result);
    }

    [RequirePermission(AppPermission.Sales, AppPermission.OrderLogs, AppPermission.Dashboard)]
    [HttpGet("Details")]
    public async Task<IActionResult> GetDetails([FromQuery] string number)
    {
        var result = await sender.Send(new GetOrderQuery(number));

        return base.OperationResult(result);
    }

    [RequirePermission(AppPermission.Sales)]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await sender.Send(new DeleteOrderCommand(id));
        return base.OperationResult(result);
    }

    [RequirePermission(AppPermission.Sales)]
    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateOrderStatusCommand command)
    {
        var result = await sender.Send(command);
        return base.OperationResult(result);
    }

    [RequirePermission(AppPermission.Sales)]
    [HttpPut("change-payment-method")]
    public async Task<IActionResult> ChangePaymentMethod([FromBody] ChangePaymentMethodDto request)
    {
        var result = await sender.Send(new ChangeOrderPaymentMethodCommand(request));
        return base.OperationResult(result);
    }

    [RequirePermission(AppPermission.OrderLogs)]
    [HttpGet("payment-method-logs")]
    public async Task<IActionResult> GetPaymentMethodLogs([FromQuery] OrderPaymentMethodLogPageParameters pageParameters)
    {
        var result = await sender.Send(new GetOrderPaymentMethodLogsQuery(pageParameters));
        return base.OperationResult(result);
    }
}