using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Currencies.Commands.Delete;

public record DeleteCurrencyCommand(int Id) : IRequest<OperationResult<bool>>
{
}
public class DeleteCurrencyCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteCurrencyCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteCurrencyCommand request, CancellationToken cancellationToken)
    {
        var currency = await unitOfWork.CurrencyRepository.GetByIdAsync(request.Id);
        if (currency == null)
            return OperationResult<bool>.FailureResult("Currency not found");

        var storeCount = await unitOfWork.CurrencyRepository.CountStoresUsingAsync(request.Id);
        if (storeCount > 0)
            return OperationResult<bool>.FailureResult($"Cannot delete '{currency.Code}' - it is used by {storeCount} store(s). Assign a different currency to the store first.");

        await unitOfWork.CurrencyRepository.DeleteAsync(currency);

        return OperationResult<bool>.SuccessResult(true);
    }
}
