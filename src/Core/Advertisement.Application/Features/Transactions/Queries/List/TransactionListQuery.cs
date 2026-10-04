using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Transactions.Dto;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Transactions.Queries.List;

public record TransactionListQuery(TransactionPageParameters PageParameters) : IRequest<OperationResult<PaginatedResponse<TransactionResponse>>>
{
}

public class TransactionListQueryHandler(IUnitOfWork unitOfWork,IIdentityService identityService) : IRequestHandler<TransactionListQuery, OperationResult<PaginatedResponse<TransactionResponse>>>
{

    public async ValueTask<OperationResult<PaginatedResponse<TransactionResponse>>> Handle(TransactionListQuery request, CancellationToken cancellationToken)
    {
        request.PageParameters.StoreId ??= identityService.GetStoreId();
        var transactions = await unitOfWork.TransactionRepository.GetListAsync(request.PageParameters);

        return OperationResult<PaginatedResponse<TransactionResponse>>.SuccessResult(transactions);
    }
}
