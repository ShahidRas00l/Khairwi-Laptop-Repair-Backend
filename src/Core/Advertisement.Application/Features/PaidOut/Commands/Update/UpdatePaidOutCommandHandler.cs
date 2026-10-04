using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.PaidOut.Commands.Update;

public class UpdatePaidOutCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdatePaidOutCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdatePaidOutCommand request, CancellationToken cancellationToken)
    {
        var paidOut = await unitOfWork.PaidOutRepository.GetAsync(request.Id);
        if (paidOut == null)
            return OperationResult<bool>.FailureResult("PaidOut not found");
        paidOut.Description = request.Description;
        paidOut.Amount = request.Amount;
        await unitOfWork.PaidOutRepository.UpdateAsync(paidOut);
        return OperationResult<bool>.SuccessResult(true);
    }
}
