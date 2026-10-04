using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Advertisement.Application.Services;
using Advertisement.Domain.Entities;
using Advertisement.Domain.Enums;
using Mediator;

namespace Advertisement.Application.Features.Returns.Commands.Create;

public class CreateReturnCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService, IDeviceLogService deviceLogService) : IRequestHandler<CreateReturnCommand, OperationResult<int>>
{
    public async ValueTask<OperationResult<int>> Handle(CreateReturnCommand request, CancellationToken cancellationToken)
    {
        var userId = identityService.GetUserId();
        var order = await unitOfWork.OrderRepository.GetAsync(request.OrderId);
        if (order == null)
            return OperationResult<int>.FailureResult("Order not found");

        var existingReturns = await unitOfWork.ReturnRepository.GetByOrderIdAsync(request.OrderId);
        var alreadyRefundedAmount = existingReturns.Sum(r => r.TotalRefundAmount);

        var orderItems = await unitOfWork.OrderRepository.GetItemsAsync(request.OrderId);

        var totalRefundAmount = request.Items.Sum(i => i.RefundAmount);

        if (alreadyRefundedAmount + totalRefundAmount > order.GrandTotal)
            return OperationResult<int>.FailureResult("Refund amount exceeds order total refundable amount");

        // Validate that cash + card refund amounts equal total refund amount
        if (request.CashRefundAmount + request.CardRefundAmount != totalRefundAmount)
            return OperationResult<int>.FailureResult("Cash and card refund amounts must sum up to the total refund amount");

        var returnEntity = new Return
        {
            OrderId = request.OrderId,
            ReturnedById = userId,
            Notes = request.Notes,
            Items = [],
            TotalRefundAmount = totalRefundAmount,
            CashRefundAmount = request.CashRefundAmount,
            CardRefundAmount = request.CardRefundAmount,
            StoreId = identityService.GetStoreId()
        };

        foreach (var item in request.Items)
        {
            var orderItem = orderItems.FirstOrDefault(oi => oi.Id == item.OrderItemId);
            if (orderItem == null)
                return OperationResult<int>.FailureResult($"Order item {item.OrderItemId} not found in order");

            var returnItem = new ReturnItem
            {
                Name = orderItem.Name,
                Quantity = item.Quantity,
                RefundAmount = item.RefundAmount,
                Reason = item.Reason,
                FullReturned = item.Quantity >= orderItem.Quantity,
                ProductId = orderItem.ProductId
            };
            returnEntity.Items.Add(returnItem);
        }

        await unitOfWork.ReturnRepository.AddAsync(returnEntity);

        // Log device movements for returned items
        foreach (var item in request.Items)
        {
            var orderItem = orderItems.FirstOrDefault(oi => oi.Id == item.OrderItemId);
            if (orderItem?.ProductId != null)
            {
                // Get purchase date from the product's stock batches
                var stockBatches = await unitOfWork.ProductStockRepository.GetByProductIdAsync(orderItem.ProductId, cancellationToken);
                var purchaseDate = stockBatches.FirstOrDefault()?.PurchasedDate;

                await deviceLogService.LogDeviceActionAsync(
                    orderItem.ProductId,
                    DeviceLogAction.RETURNED,
                    returnEntity.Id,
                    $"Returned {item.Quantity} unit(s) - {item.Reason}",
                    purchaseDate,
                    cancellationToken);
            }
        }

        return OperationResult<int>.SuccessResult(returnEntity.Id);
    }
}
