using Advertisement.Application.Models.ApiResult;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Advertisement.WebFramework.Filters;

/// <summary>
/// Storefront customer tokens must never reach admin APIs, even on controllers that only
/// rely on [Authorize] without a permission attribute.
/// </summary>
public sealed class CustomerRoleRestrictionFilter : IAsyncAuthorizationFilter
{
    private static readonly string[] CustomerAllowedSections = ["Portal", "Account"];

    public Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;
        if (user?.Identity?.IsAuthenticated != true || !user.IsInRole("Customer"))
            return Task.CompletedTask;

        if (context.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
            return Task.CompletedTask;

        var path = context.HttpContext.Request.Path.Value ?? string.Empty;
        var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

        var isCustomerApi = segments.Length >= 3
            && segments[0].Equals("api", StringComparison.OrdinalIgnoreCase)
            && CustomerAllowedSections.Any(s => segments[2].Equals(s, StringComparison.OrdinalIgnoreCase));

        if (isCustomerApi)
            return Task.CompletedTask;

        context.Result = new ObjectResult(new ApiResult(false, ApiResultStatusCode.Forbidden, "Customer accounts cannot access this endpoint."))
        {
            StatusCode = StatusCodes.Status403Forbidden
        };

        return Task.CompletedTask;
    }
}
