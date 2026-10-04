using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Mediator;

namespace Advertisement.Application.Features.Orders.Commands.ChangePaymentMethod;

public class ChangeOrderPaymentMethodCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService)
    : IRequestHandler<ChangeOrderPaymentMethodCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(ChangeOrderPaymentMethodCommand request, CancellationToken cancellationToken)
    {
        var order = await unitOfWork.OrderRepository.GetByIdAsync(request.Request.OrderId);
        if (order is null)
            return OperationResult<bool>.NotFoundResult("Order not found.");

        if (order.Status != 1) // Only allow changes for completed orders
            return OperationResult<bool>.FailureResult("Payment method can only be changed for completed orders.");

        var previousPaymentMethod = order.PaymentMethod;
        var newPaymentMethod = request.Request.NewPaymentMethod;

        if (previousPaymentMethod.Equals(newPaymentMethod, StringComparison.OrdinalIgnoreCase))
            return OperationResult<bool>.FailureResult("New payment method is the same as current payment method.");

        // Store previous amounts
        var previousCardAmount = order.CardAmount;
        var previousCashAmount = order.CashAmount;
        var previousTenderedAmount = order.TenderedAmount;

        // Update order based on new payment method
        if (newPaymentMethod.Equals("Cash", StringComparison.OrdinalIgnoreCase))
        {
            // Change from Card to Cash
            order.CashAmount = order.GrandTotal;
            order.CardAmount = 0;
            // Use provided tendered amount or default to grand total if not provided
            var tenderedAmount = request.Request.TenderedAmount ?? order.GrandTotal;
            order.TenderedAmount = tenderedAmount;
            order.ChangeDueAmount = Math.Max(0, tenderedAmount - order.GrandTotal);
        }
        else if (newPaymentMethod.Equals("Card", StringComparison.OrdinalIgnoreCase))
        {
            // Change from Cash to Card
            order.CardAmount = order.GrandTotal;
            order.CashAmount = 0;
            order.TenderedAmount = 0;
            order.ChangeDueAmount = 0;
        }
        else
        {
            return OperationResult<bool>.FailureResult("Invalid payment method. Only 'Cash' or 'Card' are allowed.");
        }

        order.PaymentMethod = newPaymentMethod;

        // Create log entry
        var log = new OrderPaymentMethodLog
        {
            OrderId = order.Id,
            PreviousPaymentMethod = previousPaymentMethod,
            NewPaymentMethod = newPaymentMethod,
            PreviousCardAmount = previousCardAmount,
            PreviousCashAmount = previousCashAmount,
            PreviousTenderedAmount = previousTenderedAmount,
            NewCardAmount = order.CardAmount,
            NewCashAmount = order.CashAmount,
            NewTenderedAmount = order.TenderedAmount,
            ChangedBy = identityService.GetUserId(),
            Reason = request.Request.Reason,
            ChangedAt = DateTime.UtcNow,
            StoreId = order.StoreId
        };

        await unitOfWork.OrderRepository.UpdateAsync(order);
        await unitOfWork.OrderPaymentMethodLogRepository.AddAsync(log, cancellationToken);

        return OperationResult<bool>.SuccessResult(true);
    }
}