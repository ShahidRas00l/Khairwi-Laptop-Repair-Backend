using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Stores.Commands;

public class UpdateStoreDojoSettingsCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateStoreDojoSettingsCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateStoreDojoSettingsCommand request, CancellationToken cancellationToken)
    {
        var store = await unitOfWork.StoreRepository.GetByIdAsync(request.StoreId);
        if (store == null)
            return OperationResult<bool>.FailureResult("Store not found");
        store.ApiKey = request.ApiKey;
        store.SoftwareHouseId = request.SoftwareHouseId;
        store.ResellerId = request.ResellerId;
        await unitOfWork.StoreRepository.UpdateAsync(store);
        return OperationResult<bool>.SuccessResult(true);
    }
}
