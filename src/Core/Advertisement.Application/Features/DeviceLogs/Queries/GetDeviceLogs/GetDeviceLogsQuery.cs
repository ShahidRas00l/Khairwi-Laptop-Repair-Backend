using Advertisement.Application.Features.DeviceLogs.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.DeviceLogs.Queries.GetDeviceLogs;

public record GetDeviceLogsQuery : IRequest<OperationResult<PaginatedResponse<DeviceLogResponse>>>
{
    public DeviceLogPageParameters Parameters { get; set; } = default!;
}