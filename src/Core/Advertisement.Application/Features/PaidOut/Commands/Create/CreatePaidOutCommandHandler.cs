using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.PaidOut.Commands.Create;

public class CreatePaidOutCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<CreatePaidOutCommand, OperationResult<int>>
{
    public async ValueTask<OperationResult<int>> Handle(CreatePaidOutCommand request, CancellationToken cancellationToken)
    {
        var entity = new Domain.Entities.PaidOut
        {
            Description = request.Description,
            Amount = request.Amount,
            StoreId = identityService.GetStoreId(),
        };
        await unitOfWork.PaidOutRepository.AddAsync(entity);
        return OperationResult<int>.SuccessResult(entity.Id);
    }
}
