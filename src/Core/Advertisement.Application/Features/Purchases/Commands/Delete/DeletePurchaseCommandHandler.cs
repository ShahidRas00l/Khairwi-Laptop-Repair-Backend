using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Purchases.Commands.Delete;

public class DeletePurchaseCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeletePurchaseCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeletePurchaseCommand request, CancellationToken cancellationToken)
    {
        var purchase = await unitOfWork.WalkInPurchaseRepository.GetByIdAsync(request.Id);
        if (purchase == null)
            return OperationResult<bool>.FailureResult("Purchase not found");
        // Soft delete: set DeletedTime if available, otherwise remove
        purchase.DeletedTime = DateTime.UtcNow;
        await unitOfWork.WalkInPurchaseRepository.UpdateAsync(purchase);
        return OperationResult<bool>.SuccessResult(true);
    }
}
