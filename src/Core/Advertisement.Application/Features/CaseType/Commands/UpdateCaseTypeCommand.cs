using Advertisement.Application.Features.CaseType.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CaseType.Commands;

public record UpdateCaseTypeCommand(UpdateCaseTypeDto Dto) : IRequest<OperationResult<bool>>;
