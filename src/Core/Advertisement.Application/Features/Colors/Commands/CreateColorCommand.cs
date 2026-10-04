using Advertisement.Application.Features.Colors.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Colors.Commands;

public record CreateColorCommand(CreateColorDto Dto) : IRequest<OperationResult<int>>;
