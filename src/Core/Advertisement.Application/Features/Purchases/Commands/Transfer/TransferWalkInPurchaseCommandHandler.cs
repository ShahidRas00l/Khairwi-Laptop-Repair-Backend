using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Mediator;

namespace Advertisement.Application.Features.Purchases.Commands.Transfer;

public class TransferWalkInPurchaseCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService) 
    : IRequestHandler<TransferWalkInPurchaseCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(TransferWalkInPurchaseCommand request, CancellationToken cancellationToken)
    {
        // Get the walk-in purchase
        var purchase = await unitOfWork.WalkInPurchaseRepository.GetByIdAsync(request.Dto.WalkInPurchaseId);
        if (purchase == null)
            return OperationResult<bool>.FailureResult("Walk-in purchase not found");

        var currentStoreId = identityService.GetStoreId();
        var userId = identityService.GetUserId();

        // Verify the purchase belongs to the current store
        if (purchase.StoreId != currentStoreId)
            return OperationResult<bool>.FailureResult("Cannot transfer purchase from another store");

        // Verify the target store exists
        var targetStore = await unitOfWork.StoreRepository.GetByIdAsync(request.Dto.ToStoreId);
        if (targetStore == null)
            return OperationResult<bool>.FailureResult("Target store not found");

        // Create transfer log
        var transferLog = WalkInPurchaseTransferLog.Create(
            request.Dto.WalkInPurchaseId,
            currentStoreId.Value,
            request.Dto.ToStoreId,
            userId,
            request.Dto.Notes
        );

        // Update the purchase: set new store and transfer-from store
        purchase.StoreId = request.Dto.ToStoreId;
        purchase.TransferredFromStoreId = currentStoreId;

        // Persist changes
        await unitOfWork.WalkInPurchaseTransferLogRepository.AddAsync(transferLog);
        await unitOfWork.WalkInPurchaseRepository.UpdateAsync(purchase);

        return OperationResult<bool>.SuccessResult(true);
    }
}
