using Advertisement.Application.Features.Colors.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Colors.Commands;

public record UpdateColorCommand(UpdateColorDto Dto) : IRequest<OperationResult<bool>>;
