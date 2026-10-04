using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Purchases.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Purchases.Queries.List;

public record GetPurchasesListQuery(PurchasesPageParameters PurchasesPageParameters) : IRequest<OperationResult<PaginatedResponse<PurchaseListResponse>>>
{
}

public class GetPurchasesListQueryHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<GetPurchasesListQuery, OperationResult<PaginatedResponse<PurchaseListResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<PurchaseListResponse>>> Handle(GetPurchasesListQuery request, CancellationToken cancellationToken)
    {
        request.PurchasesPageParameters.StoreId ??= identityService.GetStoreId();
        var response = await unitOfWork.WalkInPurchaseRepository.GetListAsync(request.PurchasesPageParameters);

        return OperationResult<PaginatedResponse<PurchaseListResponse>>.SuccessResult(response);
    }
}
