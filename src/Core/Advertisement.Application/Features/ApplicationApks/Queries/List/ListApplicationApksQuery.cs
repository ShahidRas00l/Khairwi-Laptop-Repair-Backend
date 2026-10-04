using Advertisement.Application.Common;
using Advertisement.Application.Features.ApplicationApks.Dto;
using Advertisement.Application.Models.ApiResult;
using Mediator;

namespace Advertisement.Application.Features.ApplicationApks.Queries.List;

public record ListApplicationApksQuery(
    PageParameters PageParameters
) : IRequest<PaginatedResponse<ApplicationApkListResponse>>;
