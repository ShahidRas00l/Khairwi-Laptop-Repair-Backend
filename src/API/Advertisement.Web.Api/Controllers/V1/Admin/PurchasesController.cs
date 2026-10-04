using Advertisement.Application.Features.Purchases.Commands.Create;
using Advertisement.Application.Features.Purchases.Commands.Update;
using Advertisement.Application.Features.Purchases.Commands.Delete;
using Advertisement.Application.Features.Purchases.Commands.UpdateStatus;
using Advertisement.Application.Features.Purchases.Commands.Transfer;
using Advertisement.Application.Features.Purchases.Commands.AddToInventory;
using Advertisement.Application.Features.Purchases.Dto;
using Advertisement.Application.Features.Purchases.Dtos;
using Advertisement.Application.Features.Purchases.Queries.Get;
using Advertisement.Application.Features.Purchases.Queries.List;
using Advertisement.Application.Features.Purchases.Queries.GetTransferLogs;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[ApiVersion("1")]
[ApiController]
[Authorize]
[Route("api/v{version:apiVersion}/Purchases")]
public class PurchasesController(ISender sender) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PurchasesPageParameters pageParameters)
    {
        var query = new GetPurchasesListQuery(pageParameters);

        var result = await sender.Send(query);

        return base.OperationResult(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await sender.Send(new GetPurchaseQuery(id));

        return base.OperationResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePurchaseDto request)
    {
        var result = await sender.Send(new CreatePurchaseCommand(request));

        return base.OperationResult(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdatePurchaseDto dto)
    {
        var result = await sender.Send(new UpdatePurchaseCommand(dto));

        return base.OperationResult(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await sender.Send(new DeletePurchaseCommand(id));

        return base.OperationResult(result);
    }

    [HttpPost("UpdateStatus")]
    public async Task<IActionResult> UpdateStatus([FromBody] UpdatePurchaseStatusCommand request)
    {
        var result = await sender.Send(request);

        return base.OperationResult(result);
    }

    [HttpPost("Transfer")]
    public async Task<IActionResult> Transfer([FromBody] TransferWalkInPurchaseDto dto)
    {
        var result = await sender.Send(new TransferWalkInPurchaseCommand(dto));

        return base.OperationResult(result);
    }
    [AllowAnonymous]
    [HttpPost("AddToInventory")]
    public async Task<IActionResult> AddToInventory([FromBody] AddPurchaseToInventoryDto dto)
    {
        var result = await sender.Send(new AddPurchaseToInventoryCommand(dto));

        return base.OperationResult(result);
    }

    [HttpGet("TransferLogs")]
    public async Task<IActionResult> GetTransferLogs([FromQuery] WalkInPurchaseTransferLogPageParameters pageParameters)
    {
        var result = await sender.Send(new GetWalkInPurchaseTransferLogsQuery(pageParameters));

        return base.OperationResult(result);
    }
}