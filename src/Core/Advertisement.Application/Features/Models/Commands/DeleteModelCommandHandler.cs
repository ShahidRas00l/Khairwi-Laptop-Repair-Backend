using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Advertisement.Application.Contracts.Persistence;
using Mediator;

namespace Advertisement.Application.Features.Models.Commands;

public class DeleteModelCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteModelCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteModelCommand request, CancellationToken cancellationToken)
    {
        var model = await unitOfWork.ModelRepository.GetByIdAsync(request.Id);
        if (model == null)
            return OperationResult<bool>.NotFoundResult("Model not found");
        await unitOfWork.ModelRepository.DeleteAsync(model);
        return OperationResult<bool>.SuccessResult(true);
    }
}
