using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Purchases.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Purchases.Queries.GetTransferLogs;

public class GetWalkInPurchaseTransferLogsQueryHandler(IUnitOfWork unitOfWork, IIdentityService identityService) 
    : IRequestHandler<GetWalkInPurchaseTransferLogsQuery, OperationResult<PaginatedResponse<WalkInPurchaseTransferLogResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<WalkInPurchaseTransferLogResponse>>> Handle(
        GetWalkInPurchaseTransferLogsQuery request, CancellationToken cancellationToken)
    {
        // Set default StoreId if not provided
        request.PageParameters.StoreId ??= identityService.GetStoreId();
        
        var result = await unitOfWork.WalkInPurchaseTransferLogRepository.GetAllAsync(request.PageParameters);
        return OperationResult<PaginatedResponse<WalkInPurchaseTransferLogResponse>>.SuccessResult(result);
    }
}
