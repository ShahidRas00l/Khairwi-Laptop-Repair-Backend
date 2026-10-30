using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Orders.Commands.Create;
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

        if (request.Command.Items is null || request.Command.Items.Count == 0)
            return OperationResult<OrderDetailsResponse>.FailureResult("Your cart is empty");

        if (request.Command.Items.Any(i => i.Quantity <= 0))
            return OperationResult<OrderDetailsResponse>.FailureResult("Invalid item quantity");

        // Never trust client-side prices: rebuild the order totals from the store catalog
        var productIds = request.Command.Items.Select(i => i.Id).Distinct().ToList();
        var products = await unitOfWork.ProductRepository.GetProductsAsync(productIds, identity.StoreId);
        if (products.Count != productIds.Count)
            return OperationResult<OrderDetailsResponse>.FailureResult("One or more products in the cart are no longer available");

        decimal subTotal = 0;
        decimal discountAmount = 0;

        var items = new List<CreateOrderItemDto>();
        foreach (var item in request.Command.Items)
        {
            var product = products.First(p => p.Id == item.Id);
            var unitPrice = product.SellingPrice;
            var unitDiscount = product.Discount ?? 0;
            var effectiveUnitPrice = unitDiscount > 0 ? unitPrice * (1 - unitDiscount / 100m) : unitPrice;
            var lineDiscount = (unitPrice - effectiveUnitPrice) * item.Quantity;

            subTotal += unitPrice * item.Quantity;
            discountAmount += lineDiscount;

            items.Add(item with
            {
                Name = product.Name,
                PurchasedPrice = product.PurchasedPrice,
                SellPrice = unitPrice,
                TotalPrice = effectiveUnitPrice * item.Quantity,
                Discount = unitDiscount,
                TotalDiscount = lineDiscount,
            });
        }

        var grandTotal = subTotal - discountAmount;

        var command = request.Command with
        {
            CustomerId = identity.CustomerId,
            Status = 4, // Pending: store prepares the order for pickup
            SubTotal = subTotal,
            Discount = 0,
            DiscountAmount = discountAmount,
            GrandTotal = grandTotal,
            Items = items,
            CardAmount = 0,
            TenderedAmount = 0,
            ChangeDueAmount = 0,
            CashAmount = grandTotal,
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

public class CancelPortalOrderCommandHandler(IPortalContextService portalContext, IUnitOfWork unitOfWork, IOrderStockService orderStockService)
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

        await orderStockService.RestoreFullOrderAsync(order, order.Id, "Order cancelled by customer", cancellationToken);

        order.Status = 3; // Cancelled
        await unitOfWork.PortalRepository.UpdateOrderAsync(order);

        return OperationResult<bool>.SuccessResult(true);
    }
}
