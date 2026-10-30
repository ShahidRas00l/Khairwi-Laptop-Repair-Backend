using Advertisement.Application.Common;
using Advertisement.Application.Features.CustomerQueries;
using Advertisement.Application.Features.CustomerQueries.Dtos;
using Advertisement.Application.Features.PortalCart;
using Advertisement.Application.Features.PortalContent;
using Advertisement.Application.Features.PortalMe;
using Advertisement.Application.Features.PortalOrders;
using Advertisement.Application.Features.PortalRepairs;
using Advertisement.Application.Features.Products.Dto;
using Advertisement.Application.Features.QuickFixes;
using Advertisement.Application.Features.QuickFixes.Dtos;
using Advertisement.Application.Features.BookRepairs.Dtos;
using Advertisement.Application.Features.Orders.Commands.Create;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Portal;

[Authorize]
[ApiVersion("1")]
[ApiController]
[Route("api/v{version:apiVersion}/Portal")]
public class PortalController(ISender sender) : BaseController
{
    [HttpGet("Me")]
    public async Task<IActionResult> Me()
    {
        var result = await sender.Send(new GetPortalProfileQuery());
        return base.OperationResult(result);
    }

    [HttpPost("Orders")]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderCommand command)
    {
        var result = await sender.Send(new CreatePortalOrderCommand(command));
        return base.OperationResult(result);
    }

    [HttpGet("Orders")]
    public async Task<IActionResult> Orders([FromQuery] PageParameters pageParameters)
    {
        var result = await sender.Send(new PortalOrdersListQuery(pageParameters));
        return base.OperationResult(result);
    }

    [HttpGet("Orders/Details")]
    public async Task<IActionResult> OrderDetails([FromQuery] string number)
    {
        var result = await sender.Send(new GetPortalOrderQuery(number));
        return base.OperationResult(result);
    }

    [HttpPatch("Orders/{id}/Cancel")]
    public async Task<IActionResult> CancelOrder(int id)
    {
        var result = await sender.Send(new CancelPortalOrderCommand(id));
        return base.OperationResult(result);
    }

    [HttpPost("Repairs")]
    public async Task<IActionResult> CreateRepair([FromBody] CreateBookRepairDto dto)
    {
        var result = await sender.Send(new CreatePortalRepairCommand(dto));
        return base.OperationResult(result);
    }

    [HttpGet("Repairs")]
    public async Task<IActionResult> Repairs([FromQuery] PageParameters pageParameters)
    {
        var result = await sender.Send(new PortalRepairsListQuery(pageParameters));
        return base.OperationResult(result);
    }

    [HttpPost("QuickFix")]
    public async Task<IActionResult> CreateQuickFix([FromBody] CreateQuickFixDto dto)
    {
        var result = await sender.Send(new CreateQuickFixCommand(dto));
        return base.OperationResult(result);
    }

    [HttpGet("QuickFix")]
    public async Task<IActionResult> QuickFixes([FromQuery] PageParameters pageParameters)
    {
        var result = await sender.Send(new MyQuickFixesQuery(pageParameters));
        return base.OperationResult(result);
    }

    [HttpPatch("QuickFix/{id}/Cancel")]
    public async Task<IActionResult> CancelQuickFix(int id)
    {
        var result = await sender.Send(new CancelQuickFixCommand(id));
        return base.OperationResult(result);
    }

    [HttpPost("Queries")]
    public async Task<IActionResult> CreateQuery([FromBody] CreateCustomerQueryDto dto)
    {
        var result = await sender.Send(new CreateCustomerQueryCommand(dto));
        return base.OperationResult(result);
    }

    [HttpGet("Queries")]
    public async Task<IActionResult> Queries([FromQuery] PageParameters pageParameters)
    {
        var result = await sender.Send(new MyCustomerQueriesQuery(pageParameters));
        return base.OperationResult(result);
    }

    [AllowAnonymous]
    [HttpGet("Products")]
    public async Task<IActionResult> Products([FromQuery] ProductsPageParameters pageParameters)
    {
        var result = await sender.Send(new PortalProductsQuery(pageParameters));
        return base.OperationResult(result);
    }

    [AllowAnonymous]
    [HttpGet("ShopFacets")]
    public async Task<IActionResult> ShopFacets([FromQuery] int? categoryId, [FromQuery] string? search)
    {
        var result = await sender.Send(new PortalShopFacetsQuery(categoryId, search));
        return base.OperationResult(result);
    }

    [AllowAnonymous]
    [HttpGet("Home")]
    public async Task<IActionResult> Home()
    {
        var result = await sender.Send(new PortalHomeQuery());
        return base.OperationResult(result);
    }

    [AllowAnonymous]
    [HttpGet("Blogs")]
    public async Task<IActionResult> Blogs()
    {
        var result = await sender.Send(new PortalBlogsQuery());
        return base.OperationResult(result);
    }

    [AllowAnonymous]
    [HttpGet("Blogs/{slug}")]
    public async Task<IActionResult> BlogDetails(string slug)
    {
        var result = await sender.Send(new PortalBlogDetailsQuery(slug));
        return base.OperationResult(result);
    }

    [HttpGet("Cart")]
    public async Task<IActionResult> Cart()
    {
        var result = await sender.Send(new PortalCartQuery());
        return base.OperationResult(result);
    }

    [HttpPost("Cart/Items")]
    public async Task<IActionResult> SaveCartItem([FromBody] SavePortalCartItemCommand command)
    {
        var result = await sender.Send(command);
        return base.OperationResult(result);
    }

    [HttpDelete("Cart/Items/{productId}")]
    public async Task<IActionResult> RemoveCartItem(int productId)
    {
        var result = await sender.Send(new RemovePortalCartItemCommand(productId));
        return base.OperationResult(result);
    }

    [HttpDelete("Cart")]
    public async Task<IActionResult> ClearCart()
    {
        var result = await sender.Send(new ClearPortalCartCommand());
        return base.OperationResult(result);
    }
}
