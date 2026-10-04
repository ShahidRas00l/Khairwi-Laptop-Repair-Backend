using Advertisement.Application.Features.Colors.Dto;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Advertisement.Application.Contracts.Persistence;
using Mediator;

namespace Advertisement.Application.Features.Colors.Commands;

public class UpdateColorCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateColorCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateColorCommand request, CancellationToken cancellationToken)
    {
        var color = await unitOfWork.ColorRepository.GetByIdAsync(request.Dto.Id);
        if (color == null)
            return OperationResult<bool>.NotFoundResult("Color not found");
        color.Name = request.Dto.Name;
        await unitOfWork.ColorRepository.UpdateAsync(color);
        return OperationResult<bool>.SuccessResult(true);
    }
}
