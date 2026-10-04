using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Purchases.Dto;
using Advertisement.Application.Models.Common;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.Purchases.Queries.Get;

public class GetPurchaseQueryHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<GetPurchaseQuery, OperationResult<PurchaseListResponse>>
{
    public async ValueTask<OperationResult<PurchaseListResponse>> Handle(GetPurchaseQuery request, CancellationToken cancellationToken)
    {
        var purchase = await unitOfWork.WalkInPurchaseRepository.GetByIdAsync(request.Id);
        if (purchase == null)
            return OperationResult<PurchaseListResponse>.FailureResult("Purchase not found");

        var response = mapper.Map<PurchaseListResponse>(purchase);

        if (purchase.StoreId.HasValue)
        {
            var store = await unitOfWork.StoreRepository.GetByIdAsync(purchase.StoreId.Value);
            if (store != null)
            {
                response.StoreName = store.Name;
                response.StoreAddress = store.Address;
            }
        }

        return OperationResult<PurchaseListResponse>.SuccessResult(response);
    }
}
