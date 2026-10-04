using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Orders.Commands.Delete;

public class DeleteOrderCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService)
    : IRequestHandler<DeleteOrderCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
    {
        // Assuming you have a method to get invoice by id (add if missing)
        var invoice = await unitOfWork.OrderRepository.GetByIdAsync(request.Id);
        if (invoice == null)
            return OperationResult<bool>.NotFoundResult("Invoice not found.");

        invoice.DeletedTime = DateTime.UtcNow;
        invoice.DeletedBy = identityService.GetUserId();

        await unitOfWork.OrderRepository.UpdateAsync(invoice);

        return OperationResult<bool>.SuccessResult(true);
    }
}