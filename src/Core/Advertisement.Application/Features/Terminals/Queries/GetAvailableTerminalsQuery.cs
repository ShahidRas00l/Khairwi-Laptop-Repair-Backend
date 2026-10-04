using Advertisement.Application.Features.Terminals.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Terminals.Queries;

public record GetAvailableTerminalsQuery(int? StoreId) : IRequest<OperationResult<List<AvailableTerminalResponse>>>;
