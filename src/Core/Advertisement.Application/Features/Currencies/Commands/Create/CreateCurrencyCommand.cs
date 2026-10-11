using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Mediator;

namespace Advertisement.Application.Features.Currencies.Commands.Create;

public record CreateCurrencyCommand(string Code, string Name, string Symbol, bool IsActive = true) : IRequest<OperationResult<bool>>
{
}
public class CreateCurrencyCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateCurrencyCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(CreateCurrencyCommand request, CancellationToken cancellationToken)
    {
        var code = request.Code?.Trim().ToUpperInvariant();
        var name = request.Name?.Trim();
        var symbol = request.Symbol?.Trim();

        if (string.IsNullOrWhiteSpace(code))
            return OperationResult<bool>.FailureResult("Currency code is required");

        if (string.IsNullOrWhiteSpace(name))
            return OperationResult<bool>.FailureResult("Currency name is required");

        if (string.IsNullOrWhiteSpace(symbol))
            return OperationResult<bool>.FailureResult("Currency symbol is required");

        var existing = await unitOfWork.CurrencyRepository.GetByCodeAsync(code);
        if (existing != null)
            return OperationResult<bool>.FailureResult($"Currency with code '{code}' already exists");

        var currency = new Currency
        {
            Code = code,
            Name = name,
            Symbol = symbol,
            IsActive = request.IsActive,
        };

        await unitOfWork.CurrencyRepository.AddAsync(currency);

        return OperationResult<bool>.SuccessResult(true);
    }
}
