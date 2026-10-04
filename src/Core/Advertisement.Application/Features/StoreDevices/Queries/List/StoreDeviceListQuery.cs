using Advertisement.Application.Features.StoreDevices.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.StoreDevices.Queries;

public record StoreDeviceListQuery(StoreDevicePageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<StoreDeviceResponse>>>;