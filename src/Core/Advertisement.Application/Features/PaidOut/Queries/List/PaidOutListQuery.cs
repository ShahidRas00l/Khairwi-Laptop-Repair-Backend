using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.PaidOut.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.PaidOut.Queries.List;

public record PaidOutListQuery(PaidOutSearchParameters PaidOutSearchParameters) : IRequest<OperationResult<PaginatedResponse<PaidOutResponse>>>;


public class PaidOutListQueryHandler(IUnitOfWork unitOfWork,IIdentityService identityService) : IRequestHandler<PaidOutListQuery, OperationResult<PaginatedResponse<PaidOutResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<PaidOutResponse>>> Handle(PaidOutListQuery request, CancellationToken cancellationToken)
    {
        request.PaidOutSearchParameters.StoreId ??= identityService.GetStoreId();
        var res = await unitOfWork.PaidOutRepository.GetListAsync(request.PaidOutSearchParameters);

        return OperationResult<PaginatedResponse<PaidOutResponse>>.SuccessResult(res);
    }
}
