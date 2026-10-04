using Advertisement.Application.Features.CaseType.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CaseType.Queries;

public record CaseTypeListQuery(CaseTypePageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<CaseTypeResponse>>>;
