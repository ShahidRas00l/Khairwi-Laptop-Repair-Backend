using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.CaseType.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CaseType.Queries;

public class CaseTypeListQueryHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<CaseTypeListQuery, OperationResult<PaginatedResponse<CaseTypeResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<CaseTypeResponse>>> Handle(CaseTypeListQuery request, CancellationToken cancellationToken)
    {
        request.PageParameters.StoreId ??= identityService.GetStoreId();
        var result = await unitOfWork.CaseTypeRepository.GetAllAsync(request.PageParameters);
        return OperationResult<PaginatedResponse<CaseTypeResponse>>.SuccessResult(result);
    }
}
