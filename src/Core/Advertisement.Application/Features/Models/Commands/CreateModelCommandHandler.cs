using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Mediator;

namespace Advertisement.Application.Features.Models.Commands;

public class CreateModelCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateModelCommand, OperationResult<int>>
{
    public async ValueTask<OperationResult<int>> Handle(CreateModelCommand request, CancellationToken cancellationToken)
    {
        var model = new Model { Name = request.Dto.Name, Make = request.Dto.Make };
        await unitOfWork.ModelRepository.CreateAsync(model);
        return OperationResult<int>.SuccessResult(model.Id);
    }
}
