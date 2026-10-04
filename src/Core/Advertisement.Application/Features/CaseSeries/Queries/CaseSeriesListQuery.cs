using Advertisement.Application.Features.CaseSeries.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CaseSeries.Queries;

public record CaseSeriesListQuery(CaseSeriesPageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<CaseSeriesResponse>>>;
