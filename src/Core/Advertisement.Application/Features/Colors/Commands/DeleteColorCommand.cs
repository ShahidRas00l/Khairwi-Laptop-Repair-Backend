using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Colors.Commands;

public record DeleteColorCommand(int Id) : IRequest<OperationResult<bool>>;
