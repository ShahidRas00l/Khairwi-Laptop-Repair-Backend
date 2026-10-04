using Advertisement.Application.Features.Categories.Commands.Create;
using Advertisement.Application.Features.Categories.Commands.Delete;
using Advertisement.Application.Features.Categories.Commands.Update;
using Advertisement.Application.Features.Categories.Queries.Lookup;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[ApiVersion("1")]
[ApiController]
[Authorize]
[Route("api/v{version:apiVersion}/Categories")]
public class CategoriesController(ISender sender) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? storeId)
    {
        var query = new CategoriesLookupQuery(storeId);

        var result = await sender.Send(query);

        return base.OperationResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCategoryCommand request)
    {
        var result = await sender.Send(request);

        return base.OperationResult(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateCategoryCommand request)
    {
        var result = await sender.Send(request);

        return base.OperationResult(result);
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await sender.Send(new DeleteCategoryCommand(id));

        return base.OperationResult(result);
    }
}