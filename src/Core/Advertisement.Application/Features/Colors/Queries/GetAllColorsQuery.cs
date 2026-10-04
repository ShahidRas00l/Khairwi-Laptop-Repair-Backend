using Advertisement.Application.Features.Colors.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Colors.Queries;

public record GetAllColorsQuery() : IRequest<OperationResult<List<ColorDto>>>;
