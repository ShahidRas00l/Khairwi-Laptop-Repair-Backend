using Advertisement.Application.Features.Models.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Models.Commands;

public record UpdateModelCommand(UpdateModelDto Dto) : IRequest<OperationResult<bool>>;
