using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.StoreDevices.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.StoreDevices.Queries;

public class StoreDeviceListQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<StoreDeviceListQuery, OperationResult<PaginatedResponse<StoreDeviceResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<StoreDeviceResponse>>> Handle(StoreDeviceListQuery request, CancellationToken cancellationToken)
    {
        var result = await unitOfWork.StoreDeviceRepository.GetAllAsync(request.PageParameters);
        return OperationResult<PaginatedResponse<StoreDeviceResponse>>.SuccessResult(result);
    }
}