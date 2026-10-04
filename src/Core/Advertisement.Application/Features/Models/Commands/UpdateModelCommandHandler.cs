using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Models.Commands;

public class UpdateModelCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateModelCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateModelCommand request, CancellationToken cancellationToken)
    {
        var model = await unitOfWork.ModelRepository.GetByIdAsync(request.Dto.Id);
        if (model == null)
            return OperationResult<bool>.NotFoundResult("Model not found");
        model.Name = request.Dto.Name;
        model.Make = request.Dto.Make;
        await unitOfWork.ModelRepository.UpdateAsync(model);
        return OperationResult<bool>.SuccessResult(true);
    }
}
