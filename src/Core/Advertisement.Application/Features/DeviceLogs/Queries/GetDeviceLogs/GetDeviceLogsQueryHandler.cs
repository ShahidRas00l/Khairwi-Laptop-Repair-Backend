using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.DeviceLogs.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.DeviceLogs.Queries.GetDeviceLogs;

public class GetDeviceLogsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IIdentityService identityService)
    : IRequestHandler<GetDeviceLogsQuery, OperationResult<PaginatedResponse<DeviceLogResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<DeviceLogResponse>>> Handle(GetDeviceLogsQuery request, CancellationToken cancellationToken)
    {
        request.Parameters.StoreId ??= identityService.GetStoreId();
        
        var deviceLogs = await unitOfWork.DeviceLogRepository.GetPagedAsync(request.Parameters, cancellationToken);

        var deviceLogResponses = mapper.Map<List<DeviceLogResponse>>(deviceLogs.Items);

        var result = new PaginatedResponse<DeviceLogResponse>(
            deviceLogResponses,
            deviceLogs.TotalCount,
            request.Parameters.PageNumber,
            request.Parameters.PageSize);

        return OperationResult<PaginatedResponse<DeviceLogResponse>>.SuccessResult(result);
    }
}