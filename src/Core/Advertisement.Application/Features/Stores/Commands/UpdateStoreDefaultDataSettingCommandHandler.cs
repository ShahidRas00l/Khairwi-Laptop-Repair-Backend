using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Stores.Commands;

public class UpdateStoreDefaultDataSettingCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateStoreDefaultDataSettingCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateStoreDefaultDataSettingCommand request, CancellationToken cancellationToken)
    {
        var store = await unitOfWork.StoreRepository.GetByIdAsync(request.StoreId);
        if (store == null)
            return OperationResult<bool>.FailureResult("Store not found");

        store.ShowDefaultData = request.ShowDefaultData;
        await unitOfWork.StoreRepository.UpdateAsync(store);

        return OperationResult<bool>.SuccessResult(true);
    }
}
