using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.CaseSeries.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CaseSeries.Queries;

public class CaseSeriesListQueryHandler(IUnitOfWork unitOfWork,IIdentityService identityService) : IRequestHandler<CaseSeriesListQuery, OperationResult<PaginatedResponse<CaseSeriesResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<CaseSeriesResponse>>> Handle(CaseSeriesListQuery request, CancellationToken cancellationToken)
    {
        request.PageParameters.StoreId ??= identityService.GetStoreId();
        var result = await unitOfWork.CaseSeriesRepository.GetAllAsync(request.PageParameters);
        return OperationResult<PaginatedResponse<CaseSeriesResponse>>.SuccessResult(result);
    }
}
