using Advertisement.Application.Features.Currencies.Commands.Create;
using Advertisement.Application.Features.Currencies.Commands.Delete;
using Advertisement.Application.Features.Currencies.Commands.Update;
using Advertisement.Application.Features.Currencies.Queries.Lookup;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[ApiVersion("1")]
[ApiController]
[Authorize]
[Route("api/v{version:apiVersion}/Currencies")]
public class CurrenciesController(ISender sender) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await sender.Send(new CurrenciesLookupQuery());

        return base.OperationResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCurrencyCommand request)
    {
        var result = await sender.Send(request);

        return base.OperationResult(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateCurrencyCommand request)
    {
        var result = await sender.Send(request);

        return base.OperationResult(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await sender.Send(new DeleteCurrencyCommand(id));

        return base.OperationResult(result);
    }
}
