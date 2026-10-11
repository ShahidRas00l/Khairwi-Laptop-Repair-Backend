using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Currencies.Commands.Update;

public record UpdateCurrencyCommand(int Id, string Code, string Name, string Symbol, bool IsActive) : IRequest<OperationResult<bool>>
{
}
public class UpdateCurrencyCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateCurrencyCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateCurrencyCommand request, CancellationToken cancellationToken)
    {
        var currency = await unitOfWork.CurrencyRepository.GetByIdAsync(request.Id);
        if (currency == null)
            return OperationResult<bool>.FailureResult("Currency not found");

        var code = request.Code?.Trim().ToUpperInvariant();
        var name = request.Name?.Trim();
        var symbol = request.Symbol?.Trim();

        if (string.IsNullOrWhiteSpace(code))
            return OperationResult<bool>.FailureResult("Currency code is required");

        if (string.IsNullOrWhiteSpace(name))
            return OperationResult<bool>.FailureResult("Currency name is required");

        if (string.IsNullOrWhiteSpace(symbol))
            return OperationResult<bool>.FailureResult("Currency symbol is required");

        var duplicate = await unitOfWork.CurrencyRepository.GetByCodeAsync(code, request.Id);
        if (duplicate != null)
            return OperationResult<bool>.FailureResult($"Currency with code '{code}' already exists");

        currency.Code = code;
        currency.Name = name;
        currency.Symbol = symbol;
        currency.IsActive = request.IsActive;

        await unitOfWork.CurrencyRepository.UpdateAsync(currency);

        return OperationResult<bool>.SuccessResult(true);
    }
}
