using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Orders.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Orders.Queries.List;

public record OrdersListQuery(OrdersListPageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<OrderListResponse>>>
{
}

public class InvoiceListQueryHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<OrdersListQuery, OperationResult<PaginatedResponse<OrderListResponse>>>
{

    public async ValueTask<OperationResult<PaginatedResponse<OrderListResponse>>> Handle(OrdersListQuery request, CancellationToken cancellationToken)
    {
        request.PageParameters.StoreId ??= identityService.GetStoreId();
        var invoices = await unitOfWork.OrderRepository.GetAllAsync(request.PageParameters);

        return OperationResult<PaginatedResponse<OrderListResponse>>.SuccessResult(invoices);
    }
}
