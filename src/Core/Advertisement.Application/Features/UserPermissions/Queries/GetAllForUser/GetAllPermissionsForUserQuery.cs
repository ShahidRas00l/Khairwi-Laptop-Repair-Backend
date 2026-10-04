using Advertisement.Application.Features.UserPermissions.Dtos;
using Mediator;

namespace Advertisement.Application.Features.UserPermissions.Queries.GetAllForUser;

public class GetAllPermissionsForUserQuery : IRequest<List<UserPermissionDto>>
{
    public int UserId { get; init; }
}
