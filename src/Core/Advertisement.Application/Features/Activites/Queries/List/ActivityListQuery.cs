using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Activites.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Activites.Queries.List;

public record ActivityListQuery(ActivityListParameters ListParameters) : IRequest<OperationResult<PaginatedResponse<ActivityResponse>>>
{
}
public class ActivityListQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<ActivityListQuery, OperationResult<PaginatedResponse<ActivityResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<ActivityResponse>>> Handle(ActivityListQuery request, CancellationToken cancellationToken)
    {
        var activites = await unitOfWork.ActivityRepository.GetListAsync(request.ListParameters);

        return OperationResult<PaginatedResponse<ActivityResponse>>.SuccessResult(activites);
    }
}
