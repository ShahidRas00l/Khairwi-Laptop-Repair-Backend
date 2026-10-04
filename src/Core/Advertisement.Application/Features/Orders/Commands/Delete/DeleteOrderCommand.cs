using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Orders.Commands.Delete;

public record DeleteOrderCommand(int Id) : IRequest<OperationResult<bool>>;