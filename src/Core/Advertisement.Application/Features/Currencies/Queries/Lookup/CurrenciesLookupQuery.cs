using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Currencies.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Currencies.Queries.Lookup;

public record CurrenciesLookupQuery : IRequest<OperationResult<List<CurrencyResponse>>>
{
}
public class CurrenciesLookupQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<CurrenciesLookupQuery, OperationResult<List<CurrencyResponse>>>
{
    public async ValueTask<OperationResult<List<CurrencyResponse>>> Handle(CurrenciesLookupQuery request, CancellationToken cancellationToken)
    {
        var currencies = await unitOfWork.CurrencyRepository.GetAllAsync();

        var response = currencies.Select(c => new CurrencyResponse
        {
            Id = c.Id,
            Code = c.Code,
            Name = c.Name,
            Symbol = c.Symbol,
            IsActive = c.IsActive,
        }).ToList();

        return OperationResult<List<CurrencyResponse>>.SuccessResult(response);
    }
}
