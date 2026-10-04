using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Products.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Products.Queries;

public record SoldDevicesListQuery(ProductsPageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<ProductResponse>>>;

public class SoldDevicesListQueryHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<SoldDevicesListQuery, OperationResult<PaginatedResponse<ProductResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<ProductResponse>>> Handle(SoldDevicesListQuery request, CancellationToken cancellationToken)
    {
        request.PageParameters.StoreId ??= identityService.GetStoreId();

        var products = await unitOfWork.ProductRepository.GetSoldDevicesAsync(request.PageParameters);

        return OperationResult<PaginatedResponse<ProductResponse>>.SuccessResult(products);
    }
}
