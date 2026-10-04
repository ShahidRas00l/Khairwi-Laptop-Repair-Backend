using Advertisement.Application.Features.Colors.Dto;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Advertisement.Application.Contracts.Persistence;
using Mediator;

namespace Advertisement.Application.Features.Colors.Commands;

public class CreateColorCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateColorCommand, OperationResult<int>>
{
    public async ValueTask<OperationResult<int>> Handle(CreateColorCommand request, CancellationToken cancellationToken)
    {
        var color = new Color { Name = request.Dto.Name };
        await unitOfWork.ColorRepository.CreateAsync(color);
        return OperationResult<int>.SuccessResult(color.Id);
    }
}
