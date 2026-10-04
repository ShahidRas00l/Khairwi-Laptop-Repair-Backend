using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Returns.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Returns.Queries.List;

public class ReturnsListQueryHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<ReturnsListQuery, OperationResult<PaginatedResponse<ReturnsListResponse>>>
{

    public async ValueTask<OperationResult<PaginatedResponse<ReturnsListResponse>>> Handle(ReturnsListQuery request, CancellationToken cancellationToken)
    {
        request.PageParameters.StoreId ??= identityService.GetStoreId();
        var result = await unitOfWork.ReturnRepository.GetAllAsync(request.PageParameters);

        return OperationResult<PaginatedResponse<ReturnsListResponse>>.SuccessResult(result);
    }
}
