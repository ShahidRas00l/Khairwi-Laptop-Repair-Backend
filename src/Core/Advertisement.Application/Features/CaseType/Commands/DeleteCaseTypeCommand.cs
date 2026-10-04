using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CaseType.Commands;

public record DeleteCaseTypeCommand(int Id) : IRequest<OperationResult<bool>>;
