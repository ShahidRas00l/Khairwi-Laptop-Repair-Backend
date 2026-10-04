using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Stores.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Stores.Queries;

public class StoresListQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<StoresListQuery, OperationResult<PaginatedResponse<StoreResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<StoreResponse>>> Handle(StoresListQuery request, CancellationToken cancellationToken)
    {
        var stores = await unitOfWork.StoreRepository.GetAllAsync(request.PageParameters);
        return OperationResult<PaginatedResponse<StoreResponse>>.SuccessResult(stores);
    }
}
