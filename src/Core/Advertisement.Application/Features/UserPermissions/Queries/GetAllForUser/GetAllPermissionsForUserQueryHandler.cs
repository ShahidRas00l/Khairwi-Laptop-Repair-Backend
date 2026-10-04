using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.UserPermissions.Dtos;
using Mediator;

namespace Advertisement.Application.Features.UserPermissions.Queries.GetAllForUser;

public class GetAllPermissionsForUserQueryHandler(IPermissionRepository permissions, IUserPermissionRepository userPermissions) : IRequestHandler<GetAllPermissionsForUserQuery, List<UserPermissionDto>>
{
    private readonly IPermissionRepository _permissions = permissions;
    private readonly IUserPermissionRepository _userPermissions = userPermissions;

    public async ValueTask<List<UserPermissionDto>> Handle(GetAllPermissionsForUserQuery request, CancellationToken cancellationToken)
    {
        var all = await _permissions.GetAllAsync(cancellationToken);
        var userPermIds = (await _userPermissions.GetByUserIdAsync(request.UserId, cancellationToken)).Select(x => (int)x.PermissionId).ToList();

        var result = all.Select(p => new UserPermissionDto
        {
            Id = p.Id,
            Name = p.Name,
            Enabled = userPermIds.Contains(p.Id)
        }).ToList();

        return result;
    }
}
