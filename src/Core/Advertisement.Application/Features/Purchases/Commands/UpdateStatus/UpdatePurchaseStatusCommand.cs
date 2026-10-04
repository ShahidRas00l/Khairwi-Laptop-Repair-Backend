using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Mediator;

namespace Advertisement.Application.Features.Purchases.Commands.UpdateStatus;

public record UpdatePurchaseStatusCommand(int PurchaseId, PurchaseStatus Status, string Description, decimal PaidOutAmount = 0) : IRequest<OperationResult<bool>>
{
}

public class UpdatePurchaseStatusCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdatePurchaseStatusCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdatePurchaseStatusCommand request, CancellationToken cancellationToken)
    {
        var purchase = await unitOfWork.WalkInPurchaseRepository.GetByIdAsync(request.PurchaseId);
        if (purchase is null)
            return OperationResult<bool>.FailureResult("Purchase not found");

        purchase.Description = request.Description;

        if (request.Status == PurchaseStatus.Completed || request.Status == PurchaseStatus.PartiallyCompleted)
        {
            if (request.PaidOutAmount <= 0)
                return OperationResult<bool>.FailureResult("Paid out amount must be greater than zero");

            var totalPaidOut = await unitOfWork.PaidOutRepository.GetTotalByPurchaseIdAsync(request.PurchaseId);
            var newTotalPaidOut = totalPaidOut + request.PaidOutAmount;

            if (newTotalPaidOut > purchase.AmountPaid)
                return OperationResult<bool>.FailureResult("Paid out amount cannot exceed the purchase amount");

            if (newTotalPaidOut == purchase.AmountPaid)
            {
                purchase.Status = PurchaseStatus.Completed;
                purchase.PaidOutAt = DateTime.UtcNow;
            }
            else
            {
                purchase.Status = PurchaseStatus.PartiallyCompleted;
                purchase.PaidOutAt = null;
            }

            await unitOfWork.WalkInPurchaseRepository.UpdateStatusAsync(purchase, request.PaidOutAmount);
            return OperationResult<bool>.SuccessResult(true);
        }

        purchase.Status = request.Status;
        purchase.PaidOutAt = request.Status == PurchaseStatus.Completed ? DateTime.UtcNow : null;

        await unitOfWork.WalkInPurchaseRepository.UpdateStatusAsync(purchase);

        return OperationResult<bool>.SuccessResult(true);
    }
}