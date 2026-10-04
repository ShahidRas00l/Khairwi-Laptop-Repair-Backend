using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.PaidOut.Commands.Update;

public record UpdatePaidOutCommand(int Id, string Description, decimal Amount) : IRequest<OperationResult<bool>>;
