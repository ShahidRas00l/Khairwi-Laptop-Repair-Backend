using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.TransactionCategory.Dto;
using Advertisement.Application.Models.Common;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.TransactionCategory.Queries.List;

public record TransactionCategoryListQuery : IRequest<OperationResult<List<TransactionCategoryResponse>>>
{
}

public class TransactionCategoryListQueryHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<TransactionCategoryListQuery, OperationResult<List<TransactionCategoryResponse>>>
{
    public async ValueTask<OperationResult<List<TransactionCategoryResponse>>> Handle(TransactionCategoryListQuery request, CancellationToken cancellationToken)
    {
        var transactionCategories = await unitOfWork.TransactionCategoryRepository.GetAllAsync();

        var response = mapper.Map<List<TransactionCategoryResponse>>(transactionCategories);

        return OperationResult<List<TransactionCategoryResponse>>.SuccessResult(response);
    }
}
