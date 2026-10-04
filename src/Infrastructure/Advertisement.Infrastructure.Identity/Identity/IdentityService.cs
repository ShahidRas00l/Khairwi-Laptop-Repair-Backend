using Advertisement.Application.Contracts.Services;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Advertisement.Infrastructure.Identity.Identity;

public class IdentityService(IHttpContextAccessor httpContextAccessor) : IIdentityService
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public int? GetStoreId()
    {
        var storeIdString = _httpContextAccessor.HttpContext?.User?.FindFirstValue("StoreId");

        if (int.TryParse(storeIdString, out var storeId))
        {
            return storeId;
        }

        return 0; // in case of super admin is logged in or store id is not found, return 0 to indicate default store
    }

    public int GetUserId()
    {
        var userIdString = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(userIdString, out var userId))
        {
            return userId;
        }

        throw new Exception("User ID is not valid or not found.");
    }
}
