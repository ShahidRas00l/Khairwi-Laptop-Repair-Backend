using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CaseType.Commands;

public class DeleteCaseTypeCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteCaseTypeCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteCaseTypeCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.CaseTypeRepository.GetByIdAsync(request.Id);
        if (entity == null)
            return OperationResult<bool>.FailureResult("CaseType not found");
        await unitOfWork.CaseTypeRepository.DeleteAsync(entity);
        return OperationResult<bool>.SuccessResult(true);
    }
}
