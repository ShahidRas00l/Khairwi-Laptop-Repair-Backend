using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.StockAdjustments.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.StockAdjustments.Queries.List;

public class StockAdjustmentsListQueryHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<StockAdjustmentsListQuery, OperationResult<PaginatedResponse<StockAdjustmentResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<StockAdjustmentResponse>>> Handle(StockAdjustmentsListQuery request, CancellationToken cancellationToken)
    {
        request.PageParameters.StoreId ??= identityService.GetStoreId();
        var response = await unitOfWork.StockAdjustmentRepository.GetAllAsync(request.PageParameters);
        return OperationResult<PaginatedResponse<StockAdjustmentResponse>>.SuccessResult(response);
    }
}
