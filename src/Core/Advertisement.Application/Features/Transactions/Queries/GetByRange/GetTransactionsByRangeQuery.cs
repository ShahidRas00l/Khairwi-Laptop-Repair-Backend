using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Transactions.Dto;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.Transactions.Queries.GetByRange;

public record GetTransactionsByRangeQuery(DateTime StartDate, DateTime EndDate, int StoreId) : IRequest<List<TransactionResponse>>
{
}

public class GetTransactionsByRangeQueryHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<GetTransactionsByRangeQuery, List<TransactionResponse>>
{
    public async ValueTask<List<TransactionResponse>> Handle(GetTransactionsByRangeQuery request, CancellationToken cancellationToken)
    {

        var transactions = await unitOfWork.TransactionRepository.GetByDateRangeAsync(request.StartDate, request.EndDate, request.StoreId);

        return mapper.Map<List<TransactionResponse>>(transactions);
    }
}