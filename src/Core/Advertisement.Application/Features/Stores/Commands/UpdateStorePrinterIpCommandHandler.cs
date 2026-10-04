using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Stores.Commands;

public class UpdateStorePrinterIpCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateStorePrinterIpCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateStorePrinterIpCommand request, CancellationToken cancellationToken)
    {
        var store = await unitOfWork.StoreRepository.GetByIdAsync(request.StoreId);
        if (store == null)
            return OperationResult<bool>.FailureResult("Store not found");
        store.PrinterIp = request.PrinterIp;
        store.VatNumber = request.VatNumber;
        store.ReceiptNotes = request.ReceiptNotes;
        store.PurchaseNotes = request.PurchaseNotes;
        await unitOfWork.StoreRepository.UpdateAsync(store);
        return OperationResult<bool>.SuccessResult(true);
    }
}
