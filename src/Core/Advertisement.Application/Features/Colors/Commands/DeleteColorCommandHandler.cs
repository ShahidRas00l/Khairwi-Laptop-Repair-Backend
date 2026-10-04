using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Advertisement.Application.Contracts.Persistence;
using Mediator;

namespace Advertisement.Application.Features.Colors.Commands;

public class DeleteColorCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteColorCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteColorCommand request, CancellationToken cancellationToken)
    {
        var color = await unitOfWork.ColorRepository.GetByIdAsync(request.Id);
        if (color == null)
            return OperationResult<bool>.NotFoundResult("Color not found");
        await unitOfWork.ColorRepository.DeleteAsync(color);
        return OperationResult<bool>.SuccessResult(true);
    }
}
