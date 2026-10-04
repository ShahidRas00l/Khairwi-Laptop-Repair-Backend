using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.BookRepairs.Commands;

public class DeleteBookRepairCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteBookRepairCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteBookRepairCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.BookRepairRepository.GetByIdAsync(request.Id);
        if (entity == null)
            return OperationResult<bool>.FailureResult("Book repair not found");

        await unitOfWork.BookRepairRepository.DeleteAsync(entity);
        return OperationResult<bool>.SuccessResult(true);
    }
}
