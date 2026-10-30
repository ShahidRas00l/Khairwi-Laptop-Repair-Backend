using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace Advertisement.WebFramework.Filters;

/// <summary>
/// Grants access when the signed-in user has at least one of the listed permissions.
/// Users in the Admin role bypass the check; [AllowAnonymous] endpoints are skipped.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public sealed class RequirePermissionAttribute : Attribute, IAsyncAuthorizationFilter
{
    private readonly AppPermission[] _permissions;

    public RequirePermissionAttribute(params AppPermission[] permissions)
    {
        _permissions = permissions;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (context.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
            return;

        var user = context.HttpContext.User;
        if (user?.Identity?.IsAuthenticated != true)
        {
            context.Result = new ObjectResult(new ApiResult(false, ApiResultStatusCode.UnAuthorized, "Please login to continue."))
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };
            return;
        }

        if (user.IsInRole("Admin"))
            return;

        var identityService = context.HttpContext.RequestServices.GetRequiredService<IIdentityService>();
        var userPermissions = context.HttpContext.RequestServices.GetRequiredService<IUserPermissionRepository>();

        var granted = (await userPermissions.GetByUserIdAsync(identityService.GetUserId(), context.HttpContext.RequestAborted))
            .Select(x => x.PermissionId)
            .ToHashSet();

        if (_permissions.Any(granted.Contains))
            return;

        context.Result = new ObjectResult(new ApiResult(false, ApiResultStatusCode.Forbidden,
            "You do not have permission to perform this action."))
        {
            StatusCode = StatusCodes.Status403Forbidden
        };
    }
}
