using Advertisement.Application.Features.CustomerDevices.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CustomerDevices.Queries;

public record GetCustomerDeviceByIdQuery(int Id) : IRequest<OperationResult<CustomerDeviceResponse>>;
