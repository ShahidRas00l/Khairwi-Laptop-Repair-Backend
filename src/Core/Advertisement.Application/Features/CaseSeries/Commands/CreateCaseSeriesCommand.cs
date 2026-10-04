using Advertisement.Application.Features.CaseSeries.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CaseSeries.Commands;

public record CreateCaseSeriesCommand(CreateCaseSeriesDto Dto) : IRequest<OperationResult<bool>>;
