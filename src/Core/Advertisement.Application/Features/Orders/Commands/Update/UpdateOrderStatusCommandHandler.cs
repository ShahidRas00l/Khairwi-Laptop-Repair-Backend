using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Orders.Commands.Update;

public class UpdateOrderStatusCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateOrderStatusCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var invoice = await unitOfWork.OrderRepository.GetByIdAsync(request.Id);
        if (invoice is null)
            return OperationResult<bool>.NotFoundResult("Order not found.");

        invoice.Status = request.Status;

        await unitOfWork.OrderRepository.UpdateAsync(invoice);

        return OperationResult<bool>.SuccessResult(true);
    }
}