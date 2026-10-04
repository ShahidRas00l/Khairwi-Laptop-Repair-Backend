using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.BookRepairs.Commands;

public record DeleteBookRepairCommand(int Id) : IRequest<OperationResult<bool>>;
