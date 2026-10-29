using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Stores.Commands;

public class UpdateStoreCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateStoreCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateStoreCommand request, CancellationToken cancellationToken)
    {
        var store = await unitOfWork.StoreRepository.GetByIdAsync(request.Store.Id);
        if (store == null)
            return OperationResult<bool>.FailureResult("Store not found");


        store.Name = request.Store.Name;
        store.Address = request.Store.Address;
        store.ContactPersonName = request.Store.ContactPersonName;
        store.ContactPersonEmail = request.Store.ContactPersonEmail;
        store.ContactPersonMobile = request.Store.ContactPersonMobile;
        store.Status = request.Store.Status;
        store.WhatsAppNumber = request.Store.WhatsAppNumber;
        store.StoreHours = request.Store.StoreHours;

        await unitOfWork.StoreRepository.UpdateAsync(store);
        return OperationResult<bool>.SuccessResult(true);
    }
}
