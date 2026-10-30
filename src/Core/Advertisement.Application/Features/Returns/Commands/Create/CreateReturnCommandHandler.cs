using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Advertisement.Application.Services;
using Advertisement.Domain.Entities;
using Mediator;

namespace Advertisement.Application.Features.Returns.Commands.Create;

public class CreateReturnCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService, IOrderStockService orderStockService) : IRequestHandler<CreateReturnCommand, OperationResult<int>>
{
    public async ValueTask<OperationResult<int>> Handle(CreateReturnCommand request, CancellationToken cancellationToken)
    {
        if (request.Items is null || request.Items.Count == 0)
            return OperationResult<int>.FailureResult("At least one item is required to create a return");

        if (request.CashRefundAmount < 0 || request.CardRefundAmount < 0)
            return OperationResult<int>.FailureResult("Refund amounts cannot be negative");

        var userId = identityService.GetUserId();
        var storeId = identityService.GetStoreId();

        var order = await unitOfWork.OrderRepository.GetAsync(request.OrderId);
        if (order == null)
            return OperationResult<int>.FailureResult("Order not found");

        if (order.Status != 1)
            return OperationResult<int>.FailureResult("Only completed orders can be returned");

        if (storeId != 0 && order.StoreId.HasValue && order.StoreId.Value != storeId)
            return OperationResult<int>.FailureResult("You can only create returns for your own store's orders");

        var orderItems = await unitOfWork.OrderRepository.GetItemsAsync(request.OrderId);

        var existingReturns = await unitOfWork.ReturnRepository.GetByOrderIdAsync(request.OrderId);
        var alreadyRefundedAmount = existingReturns.Sum(r => r.TotalRefundAmount);
        var alreadyReturnedByProduct = existingReturns
            .SelectMany(r => r.Items)
            .GroupBy(i => i.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));

        var requestedByOrderItem = new Dictionary<int, int>();
        var returnLines = new List<(OrderItem OrderItem, CreateReturnItemDto Dto)>();

        foreach (var item in request.Items)
        {
            var orderItem = orderItems.FirstOrDefault(oi => oi.Id == item.OrderItemId);
            if (orderItem == null)
                return OperationResult<int>.FailureResult($"Order item {item.OrderItemId} not found in order");

            if (item.Quantity <= 0)
                return OperationResult<int>.FailureResult($"Quantity for '{orderItem.Name}' must be greater than zero");

            if (item.RefundAmount < 0)
                return OperationResult<int>.FailureResult($"Refund amount for '{orderItem.Name}' cannot be negative");

            requestedByOrderItem.TryGetValue(orderItem.Id, out var requestedForItem);
            requestedForItem += item.Quantity;
            requestedByOrderItem[orderItem.Id] = requestedForItem;

            alreadyReturnedByProduct.TryGetValue(orderItem.ProductId, out var previouslyReturned);
            if (requestedForItem + previouslyReturned > orderItem.Quantity)
                return OperationResult<int>.FailureResult($"Cannot return more than {orderItem.Quantity} unit(s) of '{orderItem.Name}'");

            var unitPrice = orderItem.Quantity > 0 ? orderItem.TotalPrice / orderItem.Quantity : orderItem.SellPrice;
            if (item.RefundAmount > unitPrice * item.Quantity + 0.01m)
                return OperationResult<int>.FailureResult($"Refund for '{orderItem.Name}' cannot exceed the amount paid for those units");

            returnLines.Add((orderItem, item));
        }

        var totalRefundAmount = request.Items.Sum(i => i.RefundAmount);

        if (alreadyRefundedAmount + totalRefundAmount > order.GrandTotal)
            return OperationResult<int>.FailureResult("Refund amount exceeds order total refundable amount");

        if (request.CashRefundAmount + request.CardRefundAmount != totalRefundAmount)
            return OperationResult<int>.FailureResult("Cash and card refund amounts must sum up to the total refund amount");

        var returnedNowByProduct = returnLines
            .GroupBy(l => l.OrderItem.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(l => l.Dto.Quantity));

        var returnEntity = new Return
        {
            OrderId = request.OrderId,
            ReturnedById = userId,
            Notes = request.Notes,
            Items = [],
            TotalRefundAmount = totalRefundAmount,
            CashRefundAmount = request.CashRefundAmount,
            CardRefundAmount = request.CardRefundAmount,
            StoreId = storeId,
            FullReturned = orderItems.Count > 0 && orderItems.All(oi =>
            {
                alreadyReturnedByProduct.TryGetValue(oi.ProductId, out var previouslyReturned);
                returnedNowByProduct.TryGetValue(oi.ProductId, out var returnedNow);
                return previouslyReturned + returnedNow >= oi.Quantity;
            })
        };

        foreach (var (orderItem, dto) in returnLines)
        {
            alreadyReturnedByProduct.TryGetValue(orderItem.ProductId, out var previouslyReturned);
            returnedNowByProduct.TryGetValue(orderItem.ProductId, out var returnedNow);

            returnEntity.Items.Add(new ReturnItem
            {
                Name = orderItem.Name,
                Quantity = dto.Quantity,
                RefundAmount = dto.RefundAmount,
                Reason = dto.Reason,
                FullReturned = previouslyReturned + returnedNow >= orderItem.Quantity,
                ProductId = orderItem.ProductId
            });
        }

        await unitOfWork.ReturnRepository.AddAsync(returnEntity);

        foreach (var (orderItem, dto) in returnLines)
        {
            var reason = string.IsNullOrWhiteSpace(dto.Reason) ? "customer return" : dto.Reason!;
            await orderStockService.RestoreStockAsync(
                order,
                [new StockRestoreLine(orderItem.ProductId, dto.Quantity, orderItem.PurchasedPrice)],
                returnEntity.Id,
                $"Returned {dto.Quantity} unit(s) - {reason}",
                cancellationToken);
        }

        return OperationResult<int>.SuccessResult(returnEntity.Id);
    }
}
