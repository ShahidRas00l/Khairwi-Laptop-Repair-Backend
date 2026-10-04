using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Terminals.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Terminals.Queries;

public class GetAvailableTerminalsQueryHandler(IUnitOfWork unitOfWork, IDojoPaymentService dojoPaymentService, IIdentityService identityService)
    : IRequestHandler<GetAvailableTerminalsQuery, OperationResult<List<AvailableTerminalResponse>>>
{
    public async ValueTask<OperationResult<List<AvailableTerminalResponse>>> Handle(GetAvailableTerminalsQuery request, CancellationToken cancellationToken)
    {
        var storeId = request.StoreId ?? identityService.GetStoreId();
        if (storeId == null)
            return OperationResult<List<AvailableTerminalResponse>>.FailureResult("Store not found");

        var store = await unitOfWork.StoreRepository.GetByIdAsync(storeId.Value);
        if (store == null)
            return OperationResult<List<AvailableTerminalResponse>>.FailureResult("Store not found");

        if (string.IsNullOrWhiteSpace(store.ApiKey) || string.IsNullOrWhiteSpace(store.SoftwareHouseId) || string.IsNullOrWhiteSpace(store.ResellerId))
            return OperationResult<List<AvailableTerminalResponse>>.FailureResult("Dojo settings are not configured for this store");

        var terminals = await dojoPaymentService.GetAvailableTerminalsAsync(store.ApiKey, store.SoftwareHouseId, store.ResellerId, cancellationToken);

        var response = terminals.Select(t => new AvailableTerminalResponse
        {
            Id = t.Id,
            Tid = t.Properties.Tid,
            Status = t.Status,
            UpdatedAt = t.UpdatedAt
        }).ToList();

        return OperationResult<List<AvailableTerminalResponse>>.SuccessResult(response);
    }
}
