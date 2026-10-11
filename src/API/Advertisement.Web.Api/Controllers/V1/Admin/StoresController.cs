using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Stores.Commands;
using Advertisement.Application.Features.Stores.Dtos;
using Advertisement.Application.Features.Stores.Queries;
using Advertisement.Application.Features.Terminals.Commands;
using Advertisement.Application.Features.Terminals.Dtos;
using Advertisement.Application.Features.Terminals.Queries;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[Authorize]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/Stores")]
public class StoresController(ISender sender, IIdentityService identityService) : BaseController
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStoreDto model)
    {
        var query = await sender.Send(new CreateStoreCommand(model));
        return base.OperationResult(query);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateStoreDto model)
    {
        var query = await sender.Send(new UpdateStoreCommand(model));
        return base.OperationResult(query);
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] StorePageParameters pageParameters)
    {
        var result = await sender.Send(new StoresListQuery(pageParameters));
        return base.OperationResult(result);
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await sender.Send(new DeleteStoreCommand(id));
        return base.OperationResult(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await sender.Send(new GetStoreByIdQuery(id));
        return base.OperationResult(result);
    }

    [HttpPost("SetPrinterIp")]
    public async Task<IActionResult> SetPrinterIp([FromBody] UpdateStorePrinterIpDto dto)
    {
        var id = dto.StoreId ?? identityService.GetStoreId();
        var cmd = new UpdateStorePrinterIpCommand(id.Value, dto.PrinterIp, dto.VatNumber, dto.ReceiptNotes, dto.PurchaseNotes);
        var result = await sender.Send(cmd);
        return base.OperationResult(result);
    }

    [HttpPost("SetShowDefaultData")]
    public async Task<IActionResult> SetShowDefaultData([FromBody] UpdateStoreDefaultDataSettingDto dto)
    {
        var id = dto.StoreId ?? identityService.GetStoreId();
        var cmd = new UpdateStoreDefaultDataSettingCommand(id!.Value, dto.ShowDefaultData);
        var result = await sender.Send(cmd);
        return base.OperationResult(result);
    }

    [HttpPost("SetDojoSettings")]
    public async Task<IActionResult> SetDojoSettings([FromBody] UpdateStoreDojoSettingsDto dto)
    {
        var id = dto.StoreId ?? identityService.GetStoreId();
        var cmd = new UpdateStoreDojoSettingsCommand(id!.Value, dto.ApiKey, dto.SoftwareHouseId, dto.ResellerId);
        var result = await sender.Send(cmd);
        return base.OperationResult(result);
    }

    [HttpPost("SetCurrency")]
    public async Task<IActionResult> SetCurrency([FromBody] UpdateStoreCurrencyDto dto)
    {
        var id = dto.StoreId ?? identityService.GetStoreId();
        var cmd = new UpdateStoreCurrencyCommand(id!.Value, dto.CurrencyId);
        var result = await sender.Send(cmd);
        return base.OperationResult(result);
    }

    [HttpGet("AvailableTerminals")]
    public async Task<IActionResult> GetAvailableTerminals([FromQuery] int? storeId)
    {
        var result = await sender.Send(new GetAvailableTerminalsQuery(storeId));
        return base.OperationResult(result);
    }

    [HttpPost("AssignTerminal")]
    public async Task<IActionResult> AssignTerminal([FromBody] AssignTerminalDto dto)
    {
        var id = dto.StoreId ?? identityService.GetStoreId();
        var cmd = new AssignTerminalCommand(id!.Value, dto.DojoTerminalId, dto.Tid, dto.Status);
        var result = await sender.Send(cmd);
        return base.OperationResult(result);
    }

    [HttpGet("AssignedTerminals")]
    public async Task<IActionResult> GetAssignedTerminals([FromQuery] int? storeId)
    {
        var result = await sender.Send(new GetAssignedTerminalsQuery(storeId));
        return base.OperationResult(result);
    }

    [HttpDelete("AssignedTerminals/{id}")]
    public async Task<IActionResult> RemoveTerminalAssignment(int id)
    {
        var result = await sender.Send(new RemoveTerminalAssignmentCommand(id));
        return base.OperationResult(result);
    }
}
