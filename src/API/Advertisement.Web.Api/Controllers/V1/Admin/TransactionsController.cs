using Advertisement.Application.Features.Transactions.Commands.Create;
using Advertisement.Application.Features.Transactions.Commands.Delete;
using Advertisement.Application.Features.Transactions.Commands.Update;
using Advertisement.Application.Features.Transactions.Dto;
using Advertisement.Application.Features.Transactions.Queries.GetById;
using Advertisement.Application.Features.Transactions.Queries.GetByRange;
using Advertisement.Application.Features.Transactions.Queries.List;
using Advertisement.Application.Features.Transactions.Queries.Stats;
using Advertisement.Application.Features.Transactions.Queries.GetDetails;
using Advertisement.Domain.Enums;
using Advertisement.Infrastructure.Persistence;
using Advertisement.Web.Api.Services;
using Advertisement.WebFramework.BaseController;
using Advertisement.WebFramework.Filters;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[Authorize]
[RequirePermission(AppPermission.Expense)]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/Transactions")]
public class TransactionsController(ISender sender, ApplicationDbContext dbContext) : BaseController
{

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] TransactionPageParameters pageParameters)
    {
        var result = await sender.Send(new TransactionListQuery(pageParameters));
        return base.OperationResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(TransactionDto model)
    {
        var query = await sender.Send(new CreateTransactionCommand(model));
        return base.OperationResult(query);
    }

    [HttpGet("Stats")]
    public async Task<IActionResult> Stats()
    {
        var result = await sender.Send(new MonthlyFinanceStatsQuery());
        return base.OperationResult(result);
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await sender.Send(new DeleteTransactionCommand(id));
        return base.OperationResult(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateTransactionCommand command)
    {
        var result = await sender.Send(command);
        return base.OperationResult(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await sender.Send(new GetTransactionByIdQuery(id));
        return base.OperationResult(result);
    }

    [HttpGet("{id}/details")]
    public async Task<IActionResult> GetDetails(int id)
    {
        var result = await sender.Send(new GetTransactionDetailsQuery(id));
        return base.OperationResult(result);
    }

    [HttpGet("Export")]
    public async Task<IActionResult> GenerateCalculatorPdf([FromQuery] GetTransactionsByRangeQuery query)
    {
        var result = await sender.Send(query);

        var stream = ExcelGenerator.GenerateSupplierInvoicesExcel(result, dbContext);

        return File(stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "SupplierInvoices.xlsx");
    }
}
