using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Advertisement.Application.Services;
using Mediator;

namespace Advertisement.Application.Features.Orders.Commands.Delete;

public class DeleteOrderCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService, IOrderStockService orderStockService)
    : IRequestHandler<DeleteOrderCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
    {
        var invoice = await unitOfWork.OrderRepository.GetByIdAsync(request.Id);
        if (invoice == null)
            return OperationResult<bool>.NotFoundResult("Invoice not found.");

        // Voided/cancelled orders already had their stock restored when the status changed
        if (invoice.Status is 1 or 4)
            await orderStockService.RestoreFullOrderAsync(invoice, invoice.Id, "Order deleted", cancellationToken);

        invoice.DeletedTime = DateTime.UtcNow;
        invoice.DeletedBy = identityService.GetUserId();

        await unitOfWork.OrderRepository.UpdateAsync(invoice);

        return OperationResult<bool>.SuccessResult(true);
    }
}
