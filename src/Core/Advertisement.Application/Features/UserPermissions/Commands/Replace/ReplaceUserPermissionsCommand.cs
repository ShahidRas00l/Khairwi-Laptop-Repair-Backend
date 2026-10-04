using Mediator;

namespace Advertisement.Application.Features.UserPermissions.Commands.Replace;

public class ReplaceUserPermissionsCommand : IRequest<bool>
{
    public int UserId { get; init; }
    public IEnumerable<int> PermissionIds { get; init; } = Enumerable.Empty<int>();
}
