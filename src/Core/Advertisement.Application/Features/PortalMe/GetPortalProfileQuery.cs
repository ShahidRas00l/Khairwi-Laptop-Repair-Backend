using Advertisement.Application.Common;
using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.PortalMe.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Advertisement.Application.Services;
using Mediator;

namespace Advertisement.Application.Features.PortalMe;

public record GetPortalProfileQuery : IRequest<OperationResult<PortalProfileResponse>>;

public class GetPortalProfileQueryHandler(IPortalContextService portalContext, IUnitOfWork unitOfWork)
    : IRequestHandler<GetPortalProfileQuery, OperationResult<PortalProfileResponse>>
{
    public async ValueTask<OperationResult<PortalProfileResponse>> Handle(GetPortalProfileQuery request, CancellationToken cancellationToken)
    {
        var identity = await portalContext.ResolveAsync();
        if (identity is null)
            return OperationResult<PortalProfileResponse>.NotFoundResult("No customer account found for this login");

        var user = await unitOfWork.UserRepository.GetByIdAsync(identity.UserId);
        if (user is null)
            return OperationResult<PortalProfileResponse>.NotFoundResult("Account not found");

        var allPermissions = await unitOfWork.PermissionRepository.GetAllAsync(cancellationToken);
        var enabledIds = identity.EnabledPermissions.Select(p => (int)p).ToHashSet();

        var response = new PortalProfileResponse
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber ?? string.Empty,
            CustomerId = identity.CustomerId,
            StoreId = identity.StoreId,
            MemberSince = user.JoinedAt,
            Permissions = allPermissions
                .Select(p => new PortalPermissionDto { Id = p.Id, Name = p.Name, Enabled = enabledIds.Contains(p.Id) })
                .ToList(),
        };

        return OperationResult<PortalProfileResponse>.SuccessResult(response);
    }
}
