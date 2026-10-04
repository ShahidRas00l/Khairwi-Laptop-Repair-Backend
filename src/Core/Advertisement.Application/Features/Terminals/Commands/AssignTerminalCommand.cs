using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Terminals.Commands;

public record AssignTerminalCommand(int StoreId, string DojoTerminalId, string Tid, string? Status) : IRequest<OperationResult<bool>>;
