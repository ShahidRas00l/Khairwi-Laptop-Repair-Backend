using Advertisement.Application.Contracts.Persistence;
using Mediator;

namespace Advertisement.Application.Features.UserPermissions.Commands.Replace;

public class ReplaceUserPermissionsCommandHandler(IUserPermissionRepository repository) : IRequestHandler<ReplaceUserPermissionsCommand, bool>
{
    private readonly IUserPermissionRepository _repository = repository;

    public async ValueTask<bool> Handle(ReplaceUserPermissionsCommand request, CancellationToken cancellationToken)
    {
        await _repository.ReplaceAsync(request.UserId, request.PermissionIds, cancellationToken);
        return true;
    }
}
