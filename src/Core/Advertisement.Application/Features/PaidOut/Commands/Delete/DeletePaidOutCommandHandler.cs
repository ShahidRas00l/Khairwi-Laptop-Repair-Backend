using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.PaidOut.Commands.Delete;

public class DeletePaidOutCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeletePaidOutCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeletePaidOutCommand request, CancellationToken cancellationToken)
    {
        var paidOut = await unitOfWork.PaidOutRepository.GetAsync(request.Id);
        if (paidOut == null)
            return OperationResult<bool>.FailureResult("PaidOut not found");
        if (paidOut.PurchaseId.HasValue)
            return OperationResult<bool>.FailureResult("This paid out is linked to a purchase and cannot be deleted");
        await unitOfWork.PaidOutRepository.DeleteAsync(paidOut);
        return OperationResult<bool>.SuccessResult(true);
    }
}
