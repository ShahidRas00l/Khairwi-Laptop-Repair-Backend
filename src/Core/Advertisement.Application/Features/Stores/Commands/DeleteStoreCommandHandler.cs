using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Stores.Commands;

public class DeleteStoreCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteStoreCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteStoreCommand request, CancellationToken cancellationToken)
    {
        var store = await unitOfWork.StoreRepository.GetByIdAsync(request.Id);
        if (store == null)
            return OperationResult<bool>.FailureResult("Store not found");
        await unitOfWork.StoreRepository.DeleteAsync(store);
        return OperationResult<bool>.SuccessResult(true);
    }
}
