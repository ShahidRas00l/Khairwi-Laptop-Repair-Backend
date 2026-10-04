using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CustomerDevices.Commands;

public record DeleteCustomerDeviceCommand(int Id) : IRequest<OperationResult<bool>>;
