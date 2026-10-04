using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.CustomerDevices.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CustomerDevices.Queries;

public class CustomerDeviceListQueryHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<CustomerDeviceListQuery, OperationResult<PaginatedResponse<CustomerDeviceResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<CustomerDeviceResponse>>> Handle(CustomerDeviceListQuery request, CancellationToken cancellationToken)
    {
        request.PageParameters.StoreId ??= identityService.GetStoreId();
        var result = await unitOfWork.CustomerDeviceRepository.GetAllAsync(request.PageParameters);
        return OperationResult<PaginatedResponse<CustomerDeviceResponse>>.SuccessResult(result);
    }
}
