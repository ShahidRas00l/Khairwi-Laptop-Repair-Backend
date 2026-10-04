using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Models.Commands;

public record DeleteModelCommand(int Id) : IRequest<OperationResult<bool>>;
