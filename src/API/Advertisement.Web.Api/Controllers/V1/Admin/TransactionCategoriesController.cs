using Advertisement.Application.Features.TransactionCategory.Queries.List;
using Advertisement.Domain.Enums;
using Advertisement.WebFramework.BaseController;
using Advertisement.WebFramework.Filters;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[ApiVersion("1")]
[ApiController]
[Authorize]
[RequirePermission(AppPermission.Expense)]
[Route("api/v{version:apiVersion}/TransactionCategories")]
public class TransactionCategoriesController(ISender sender) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> Lookup()
    {
        var query = new TransactionCategoryListQuery();

        var result = await sender.Send(query);

        return base.OperationResult(result);
    }
}
