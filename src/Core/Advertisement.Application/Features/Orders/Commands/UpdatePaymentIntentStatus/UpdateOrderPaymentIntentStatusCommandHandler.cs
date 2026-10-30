using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Advertisement.Application.Services;
using Mediator;

namespace Advertisement.Application.Features.Orders.Commands.UpdatePaymentIntentStatus;

public class UpdateOrderPaymentIntentStatusCommandHandler(IUnitOfWork unitOfWork, IDojoPaymentService dojoPaymentService, IOrderStockService orderStockService) : IRequestHandler<UpdateOrderPaymentIntentStatusCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateOrderPaymentIntentStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await unitOfWork.OrderRepository.GetByPaymentIntentIdAsync(request.PaymentIntentId);
        if (order == null)
            return OperationResult<bool>.FailureResult("Order not found for the given payment intent");

        if (order.StoreId == null)
            return OperationResult<bool>.FailureResult("Order has no associated store");

        var store = await unitOfWork.StoreRepository.GetByIdAsync(order.StoreId.Value);
        if (store == null || string.IsNullOrWhiteSpace(store.ApiKey))
            return OperationResult<bool>.FailureResult("Dojo settings are not configured for this store");

        // Verify with Dojo directly rather than trusting the webhook payload
        var paymentIntent = await dojoPaymentService.GetPaymentIntentAsync(store.ApiKey, request.PaymentIntentId, cancellationToken);

        if (!string.Equals(paymentIntent.Reference, order.Number, StringComparison.OrdinalIgnoreCase))
            return OperationResult<bool>.FailureResult("Payment intent reference does not match the order");

        order.PaymentIntentStatus = paymentIntent.Status;

        if (string.Equals(paymentIntent.Status, "Captured", StringComparison.OrdinalIgnoreCase))
        {
            order.Status = 1; // Completed
        }
        else if (string.Equals(paymentIntent.Status, "Canceled", StringComparison.OrdinalIgnoreCase))
        {
            // Card payments are saved as Pending after the stock was already deducted
            if (order.Status is 1 or 4)
                await orderStockService.RestoreFullOrderAsync(order, order.Id, "Card payment cancelled", cancellationToken);

            order.Status = 2; // Void
        }

        await unitOfWork.OrderRepository.UpdateAsync(order);

        return OperationResult<bool>.SuccessResult(true);
    }
}
