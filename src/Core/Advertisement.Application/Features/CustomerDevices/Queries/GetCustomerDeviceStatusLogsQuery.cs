using Advertisement.Application.Features.CustomerDevices.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CustomerDevices.Queries;

public record GetCustomerDeviceStatusLogsQuery(int CustomerDeviceId) : IRequest<OperationResult<List<CustomerDeviceStatusLogResponse>>>;
