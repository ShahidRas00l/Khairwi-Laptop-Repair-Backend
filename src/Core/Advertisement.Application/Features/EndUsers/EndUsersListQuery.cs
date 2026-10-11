using Advertisement.Application.Common;
using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.EndUsers.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.EndUsers;

public record EndUserPageParameters : PageParameters
{
    public int? StoreId { get; set; }
    public string? Search { get; set; }
}

public record EndUserPermissionFlag(int Id, string Name, bool Enabled);

public record EndUserResponse
{
    public int UserId { get; set; }
    public int? CustomerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public int Status { get; set; }
    public DateTime? JoinedAt { get; set; }
    public List<EndUserPermissionFlag> PortalPermissions { get; set; } = [];
}

public record EndUsersListQuery(EndUserPageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<EndUserResponse>>>;

public class EndUsersListQueryHandler(IUnitOfWork unitOfWork, IIdentityService identityService)
    : IRequestHandler<EndUsersListQuery, OperationResult<PaginatedResponse<EndUserResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<EndUserResponse>>> Handle(EndUsersListQuery request, CancellationToken cancellationToken)
    {
        request.PageParameters.StoreId ??= identityService.GetStoreId();
        var result = await unitOfWork.EndUserRepository.GetAllAsync(request.PageParameters);
        return OperationResult<PaginatedResponse<EndUserResponse>>.SuccessResult(result);
    }
}
