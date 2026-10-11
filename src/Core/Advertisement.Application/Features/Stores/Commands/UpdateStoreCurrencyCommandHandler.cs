using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Stores.Commands;

public class UpdateStoreCurrencyCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateStoreCurrencyCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateStoreCurrencyCommand request, CancellationToken cancellationToken)
    {
        var store = await unitOfWork.StoreRepository.GetByIdAsync(request.StoreId);
        if (store == null)
            return OperationResult<bool>.FailureResult("Store not found");

        var currency = await unitOfWork.CurrencyRepository.GetByIdAsync(request.CurrencyId);
        if (currency == null)
            return OperationResult<bool>.FailureResult("Currency not found");

        if (!currency.IsActive)
            return OperationResult<bool>.FailureResult($"Currency '{currency.Code}' is inactive. Activate it first.");

        store.CurrencyId = request.CurrencyId;
        await unitOfWork.StoreRepository.UpdateAsync(store);

        return OperationResult<bool>.SuccessResult(true);
    }
}
