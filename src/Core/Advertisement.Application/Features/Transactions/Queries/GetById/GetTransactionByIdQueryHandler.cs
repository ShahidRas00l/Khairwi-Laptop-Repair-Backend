using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Transactions.Dto;
using Advertisement.Application.Models.Common;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.Transactions.Queries.GetById;

public class GetTransactionByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<GetTransactionByIdQuery, OperationResult<TransactionResponse>>
{
    public async ValueTask<OperationResult<TransactionResponse>> Handle(GetTransactionByIdQuery request, CancellationToken cancellationToken)
    {
        var transaction = await unitOfWork.TransactionRepository.GetByIdAsync(request.Id);
        if (transaction == null)
            return OperationResult<TransactionResponse>.NotFoundResult("Transaction not found.");

        var response = mapper.Map<TransactionResponse>(transaction);
        return OperationResult<TransactionResponse>.SuccessResult(response);
    }
}