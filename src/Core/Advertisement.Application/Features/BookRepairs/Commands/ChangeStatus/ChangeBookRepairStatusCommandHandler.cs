using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Enums;
using Mediator;

namespace Advertisement.Application.Features.BookRepairs.Commands;

public class ChangeBookRepairStatusCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<ChangeBookRepairStatusCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(ChangeBookRepairStatusCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.BookRepairRepository.GetByIdAsync(request.Id);
        if (entity == null)
            return OperationResult<bool>.FailureResult("Book repair not found");

        if (request.Status != BookRepairStatus.Complete && request.Status != BookRepairStatus.Cancelled)
            return OperationResult<bool>.FailureResult("Status can only be Complete or Cancelled");

        entity.UpdateStatus(request.Status);

        await unitOfWork.BookRepairRepository.UpdateAsync(entity);
        return OperationResult<bool>.SuccessResult(true);
    }
}
