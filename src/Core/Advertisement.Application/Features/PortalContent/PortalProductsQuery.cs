using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Products.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.PortalContent;

// Public storefront catalog: always scoped to the portal store, never to the caller
public record PortalProductsQuery(ProductsPageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<PortalProductResponse>>>;

public class PortalProductsQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<PortalProductsQuery, OperationResult<PaginatedResponse<PortalProductResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<PortalProductResponse>>> Handle(PortalProductsQuery request, CancellationToken cancellationToken)
    {
        request.PageParameters.StoreId = request.PageParameters.StoreId is > 0
            ? request.PageParameters.StoreId
            : 1;
        request.PageParameters.IsMenu = true;
        request.PageParameters.IsExport = false;

        var products = await unitOfWork.ProductRepository.GetAllAsync(request.PageParameters);

        var response = new PaginatedResponse<PortalProductResponse>(
            [.. products.Items.Select(PortalProductResponse.From)],
            products.TotalCount,
            products.PageNumber,
            request.PageParameters.PageSize);

        return OperationResult<PaginatedResponse<PortalProductResponse>>.SuccessResult(response);
    }
}
