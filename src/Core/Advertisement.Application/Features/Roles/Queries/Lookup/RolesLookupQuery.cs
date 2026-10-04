using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Roles.Dto;
using Advertisement.Application.Models.Common;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.Roles.Queries.Lookup;

public record RolesLookupQuery : IRequest<OperationResult<List<RoleResponse>>>
{
}

public class RolesLookupQueryHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<RolesLookupQuery, OperationResult<List<RoleResponse>>>
{
    public async ValueTask<OperationResult<List<RoleResponse>>> Handle(RolesLookupQuery request, CancellationToken cancellationToken)
    {
        var roles = await unitOfWork.RoleRepository.GetAllAsync();

        var roleResponses = mapper.Map<List<RoleResponse>>(roles);
        return OperationResult<List<RoleResponse>>.SuccessResult(roleResponses);
    }
}
