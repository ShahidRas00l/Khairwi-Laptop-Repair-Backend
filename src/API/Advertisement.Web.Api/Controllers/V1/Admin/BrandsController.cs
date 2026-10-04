using Advertisement.Application.Features.Brands.Commands.Create;
using Advertisement.Application.Features.Brands.Commands.Delete;
using Advertisement.Application.Features.Brands.Commands.Update;
using Advertisement.Application.Features.Brands.Queries.Lookup;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[ApiVersion("1")]
[ApiController]
[Authorize]
[Route("api/v{version:apiVersion}/Brands")]
public class BrandsController(ISender sender) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll(int? storeId)
    {
        var query = new BrandsLookupQuery(storeId);

        var result = await sender.Send(query);

        return base.OperationResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateBrandCommand request)
    {
        var result = await sender.Send(request);

        return base.OperationResult(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateBrandCommand request)
    {
        var result = await sender.Send(request);

        return base.OperationResult(result);
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await sender.Send(new DeleteBrandCommand(id));

        return base.OperationResult(result);
    }
}