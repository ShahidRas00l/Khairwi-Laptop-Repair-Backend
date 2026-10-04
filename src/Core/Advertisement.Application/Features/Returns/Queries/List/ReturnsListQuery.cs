using Advertisement.Application.Features.Returns.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Returns.Queries.List;

public record ReturnsListQuery(ReturnsListPageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<ReturnsListResponse>>>;
