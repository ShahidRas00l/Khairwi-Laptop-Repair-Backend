using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.PaidOut.Commands.Create;

public record CreatePaidOutCommand(string Description, decimal Amount) : IRequest<OperationResult<int>>;
