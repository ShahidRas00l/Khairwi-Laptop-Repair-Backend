#nullable enable
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Orders.Commands.Update;

public record UpdateOrderStatusCommand(
    int Id,
    int Status
) : IRequest<OperationResult<bool>>;