using Advertisement.Application.Features.CaseSeries.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CaseSeries.Commands;

public record UpdateCaseSeriesCommand(UpdateCaseSeriesDto Dto) : IRequest<OperationResult<bool>>;
