using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Terminals.Commands;

public record RemoveTerminalAssignmentCommand(int Id) : IRequest<OperationResult<bool>>;
