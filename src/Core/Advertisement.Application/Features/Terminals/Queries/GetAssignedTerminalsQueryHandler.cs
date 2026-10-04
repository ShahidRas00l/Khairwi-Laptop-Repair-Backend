using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Terminals.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Terminals.Queries;

public class GetAssignedTerminalsQueryHandler(IUnitOfWork unitOfWork, IIdentityService identityService)
    : IRequestHandler<GetAssignedTerminalsQuery, OperationResult<List<AssignedTerminalResponse>>>
{
    public async ValueTask<OperationResult<List<AssignedTerminalResponse>>> Handle(GetAssignedTerminalsQuery request, CancellationToken cancellationToken)
    {
        var storeId = request.StoreId ?? identityService.GetStoreId();
        if (storeId == null)
            return OperationResult<List<AssignedTerminalResponse>>.FailureResult("Store not found");

        var terminals = await unitOfWork.StoreTerminalRepository.GetByStoreIdAsync(storeId.Value);

        var response = terminals.Select(t => new AssignedTerminalResponse
        {
            Id = t.Id,
            DojoTerminalId = t.DojoTerminalId,
            Tid = t.Tid,
            Status = t.Status,
            CreatedTime = t.CreatedTime
        }).ToList();

        return OperationResult<List<AssignedTerminalResponse>>.SuccessResult(response);
    }
}
