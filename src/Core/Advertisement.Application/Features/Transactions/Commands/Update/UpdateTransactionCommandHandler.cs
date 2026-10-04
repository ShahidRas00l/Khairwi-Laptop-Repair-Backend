using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Transactions.Commands.Update;

public class UpdateTransactionCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateTransactionCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateTransactionCommand request, CancellationToken cancellationToken)
    {
        var transaction = await unitOfWork.TransactionRepository.GetByIdAsync(request.Id);
        if (transaction == null)
            return OperationResult<bool>.NotFoundResult("Transaction not found.");
         
        transaction.Description = request.Description;
        transaction.ReferenceNumber = request.ReferenceNumber;
        transaction.Amount = request.Amount;
        transaction.Date = request.Date;
        transaction.Status = request.Status; 
        transaction.SupplierId = request.SupplierId;

        await unitOfWork.TransactionRepository.UpdateAsync(transaction);

        return OperationResult<bool>.SuccessResult(true);
    }
}