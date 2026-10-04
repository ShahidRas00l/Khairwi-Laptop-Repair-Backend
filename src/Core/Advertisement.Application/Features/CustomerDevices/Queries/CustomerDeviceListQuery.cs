using Advertisement.Application.Features.CustomerDevices.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CustomerDevices.Queries;

public record CustomerDeviceListQuery(CustomerDevicePageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<CustomerDeviceResponse>>>;
