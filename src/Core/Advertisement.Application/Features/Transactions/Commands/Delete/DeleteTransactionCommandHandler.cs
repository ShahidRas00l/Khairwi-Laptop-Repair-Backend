using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Transactions.Commands.Delete;

public class DeleteTransactionCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService)
    : IRequestHandler<DeleteTransactionCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteTransactionCommand request, CancellationToken cancellationToken)
    {
        var transaction = await unitOfWork.TransactionRepository.GetByIdAsync(request.Id);
        if (transaction == null)
            return OperationResult<bool>.NotFoundResult("Transaction not found.");

        transaction.DeletedTime = DateTime.UtcNow;
        transaction.DeletedBy = identityService.GetUserId();

        await unitOfWork.TransactionRepository.UpdateAsync(transaction);

        return OperationResult<bool>.SuccessResult(true);
    }
}