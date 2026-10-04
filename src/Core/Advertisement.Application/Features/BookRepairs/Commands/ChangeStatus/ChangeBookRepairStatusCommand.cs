using Advertisement.Application.Models.Common;
using Advertisement.Domain.Enums;
using Mediator;

namespace Advertisement.Application.Features.BookRepairs.Commands;

public record ChangeBookRepairStatusCommand(int Id, BookRepairStatus Status) : IRequest<OperationResult<bool>>;
