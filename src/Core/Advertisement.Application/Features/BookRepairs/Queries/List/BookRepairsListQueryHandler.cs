using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.BookRepairs.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.BookRepairs.Queries;

public class BookRepairsListQueryHandler(IUnitOfWork unitOfWork, IIdentityService identityService)
    : IRequestHandler<BookRepairsListQuery, OperationResult<PaginatedResponse<BookRepairResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<BookRepairResponse>>> Handle(BookRepairsListQuery request, CancellationToken cancellationToken)
    {
        request.PageParameters.StoreId ??= identityService.GetStoreId();
        var response = await unitOfWork.BookRepairRepository.GetAllAsync(request.PageParameters);
        return OperationResult<PaginatedResponse<BookRepairResponse>>.SuccessResult(response);
    }
}
