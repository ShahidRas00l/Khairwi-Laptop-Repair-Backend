using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Domain.Enums;

namespace Advertisement.Application.Services;

public record PortalIdentity(int UserId, int CustomerId, int StoreId, List<AppPermission> EnabledPermissions)
{
    public bool Has(AppPermission permission) => EnabledPermissions.Contains(permission);
}

public interface IPortalContextService
{
    Task<PortalIdentity?> ResolveAsync();
}

public class PortalContextService(IUnitOfWork unitOfWork, IIdentityService identityService) : IPortalContextService
{
    public async Task<PortalIdentity?> ResolveAsync()
    {
        // Anonymous visitors browse the public storefront: no identity, no customer
        int userId;
        try
        {
            userId = identityService.GetUserId();
        }
        catch (Exception)
        {
            return null;
        }

        var customer = await unitOfWork.CustomerRepository.GetByUserIdAsync(userId);
        if (customer is null)
            return null;

        var permissions = await unitOfWork.UserPermissionRepository.GetByUserIdAsync(userId);

        return new PortalIdentity(
            userId,
            customer.Id,
            customer.StoreId ?? identityService.GetStoreId() ?? 1,
            permissions.Select(p => p.PermissionId).ToList());
    }
}
