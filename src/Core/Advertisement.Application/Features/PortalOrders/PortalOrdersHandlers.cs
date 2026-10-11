using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Orders.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Advertisement.Application.Services;
using Advertisement.Domain.Enums;
using Mediator;

namespace Advertisement.Application.Features.PortalOrders;

public class CreatePortalOrderCommandHandler(IPortalContextService portalContext, IUnitOfWork unitOfWork, ISender sender)
    : IRequestHandler<CreatePortalOrderCommand, OperationResult<OrderDetailsResponse>>
{
    public async ValueTask<OperationResult<OrderDetailsResponse>> Handle(CreatePortalOrderCommand request, CancellationToken cancellationToken)
    {
        var identity = await portalContext.ResolveAsync();
        if (identity is null)
            return OperationResult<OrderDetailsResponse>.FailureResult("No customer account found for this login");

        if (!identity.Has(AppPermission.PortalOrders))
            return OperationResult<OrderDetailsResponse>.FailureResult("Ordering is not enabled for your account. Please contact the store.");

        var command = request.Command with
        {
            CustomerId = identity.CustomerId,
            Status = 4, // Pending: store prepares the order for pickup
            CardAmount = 0,
            TenderedAmount = 0,
            ChangeDueAmount = 0,
            CashAmount = request.Command.GrandTotal,
            PaymentMethod = "Cash On Pickup",
        };

        return await sender.Send(command, cancellationToken);
    }
}

public class PortalOrdersListQueryHandler(IPortalContextService portalContext, IUnitOfWork unitOfWork)
    : IRequestHandler<PortalOrdersListQuery, OperationResult<PaginatedResponse<OrderListResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<OrderListResponse>>> Handle(PortalOrdersListQuery request, CancellationToken cancellationToken)
    {
        var identity = await portalContext.ResolveAsync();
        if (identity is null)
            return OperationResult<PaginatedResponse<OrderListResponse>>.FailureResult("No customer account found for this login");

        var response = await unitOfWork.PortalRepository.GetOrdersByCustomerAsync(identity.CustomerId, request.PageParameters);
        return OperationResult<PaginatedResponse<OrderListResponse>>.SuccessResult(response);
    }
}

public class GetPortalOrderQueryHandler(IPortalContextService portalContext, IUnitOfWork unitOfWork)
    : IRequestHandler<GetPortalOrderQuery, OperationResult<OrderDetailsResponse>>
{
    public async ValueTask<OperationResult<OrderDetailsResponse>> Handle(GetPortalOrderQuery request, CancellationToken cancellationToken)
    {
        var identity = await portalContext.ResolveAsync();
        if (identity is null)
            return OperationResult<OrderDetailsResponse>.FailureResult("No customer account found for this login");

        var order = await unitOfWork.PortalRepository.GetOrderDetailsByNumberAsync(request.Number, identity.CustomerId);
        if (order is null)
            return OperationResult<OrderDetailsResponse>.NotFoundResult("Order not found");

        return OperationResult<OrderDetailsResponse>.SuccessResult(order);
    }
}

public class CancelPortalOrderCommandHandler(IPortalContextService portalContext, IUnitOfWork unitOfWork)
    : IRequestHandler<CancelPortalOrderCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(CancelPortalOrderCommand request, CancellationToken cancellationToken)
    {
        var identity = await portalContext.ResolveAsync();
        if (identity is null)
            return OperationResult<bool>.FailureResult("No customer account found for this login");

        var order = await unitOfWork.PortalRepository.GetOrderByIdForCustomerAsync(request.OrderId, identity.CustomerId);
        if (order is null)
            return OperationResult<bool>.NotFoundResult("Order not found");

        if (order.Status != 4)
            return OperationResult<bool>.FailureResult("Only pending orders can be cancelled");

        order.Status = 3; // Cancelled
        await unitOfWork.PortalRepository.UpdateOrderAsync(order);

        return OperationResult<bool>.SuccessResult(true);
    }
}
