using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Advertisement.Application.Services;
using Mediator;

namespace Advertisement.Application.Features.Orders.Commands.Update;

public class UpdateOrderStatusCommandHandler(IUnitOfWork unitOfWork, IOrderStockService orderStockService)
    : IRequestHandler<UpdateOrderStatusCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var invoice = await unitOfWork.OrderRepository.GetByIdAsync(request.Id);
        if (invoice is null)
            return OperationResult<bool>.NotFoundResult("Order not found.");

        if (request.Status is < 1 or > 4)
            return OperationResult<bool>.FailureResult("Invalid order status.");

        if (invoice.Status == request.Status)
            return OperationResult<bool>.SuccessResult(true);

        if (invoice.Status is 2 or 3 && request.Status == 1)
            return OperationResult<bool>.FailureResult("A voided or cancelled order cannot be completed again.");

        var stockWasDeducted = invoice.Status is 1 or 4;
        var stockMustBeRestored = request.Status is 2 or 3;

        if (stockWasDeducted && stockMustBeRestored)
        {
            var reason = request.Status == 2 ? "Order voided" : "Order cancelled";
            await orderStockService.RestoreFullOrderAsync(invoice, invoice.Id, reason, cancellationToken);
        }

        invoice.Status = request.Status;
        invoice.ModifiedDate = DateTime.UtcNow;

        await unitOfWork.OrderRepository.UpdateAsync(invoice);

        return OperationResult<bool>.SuccessResult(true);
    }
}
