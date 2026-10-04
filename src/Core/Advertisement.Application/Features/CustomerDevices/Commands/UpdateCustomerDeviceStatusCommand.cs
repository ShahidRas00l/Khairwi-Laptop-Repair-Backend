using Advertisement.Application.Features.CustomerDevices.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CustomerDevices.Commands;

public record UpdateCustomerDeviceStatusCommand(UpdateCustomerDeviceStatusDto Dto) : IRequest<OperationResult<bool>>;
