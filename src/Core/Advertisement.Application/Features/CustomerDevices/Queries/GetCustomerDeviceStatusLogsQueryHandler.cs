using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.CustomerDevices.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CustomerDevices.Queries;

public class GetCustomerDeviceStatusLogsQueryHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<GetCustomerDeviceStatusLogsQuery, OperationResult<List<CustomerDeviceStatusLogResponse>>>
{
    public async ValueTask<OperationResult<List<CustomerDeviceStatusLogResponse>>> Handle(GetCustomerDeviceStatusLogsQuery request, CancellationToken cancellationToken)
    {
        var storeId = identityService.GetStoreId();
        var result = await unitOfWork.CustomerDeviceStatusLogRepository.GetAllAsync(request.CustomerDeviceId, storeId.Value);
        return OperationResult<List<CustomerDeviceStatusLogResponse>>.SuccessResult(result);
    }
}
