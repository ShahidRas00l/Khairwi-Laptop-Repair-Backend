using Advertisement.Application.Features.ApplicationApks.Dto;
using Mediator;

namespace Advertisement.Application.Features.ApplicationApks.Queries.CheckUpdate;

public record CheckUpdateQuery(
    int CurrentVersionCode
) : IRequest<CheckUpdateResponse>;
