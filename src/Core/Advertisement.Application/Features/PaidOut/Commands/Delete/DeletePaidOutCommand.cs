using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.PaidOut.Commands.Delete;

public record DeletePaidOutCommand(int Id) : IRequest<OperationResult<bool>>;
