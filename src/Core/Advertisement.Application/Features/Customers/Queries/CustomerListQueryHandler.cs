using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.Customers.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Customers.Queries;

public class CustomerListQueryHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<CustomerListQuery, OperationResult<PaginatedResponse<CustomerResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<CustomerResponse>>> Handle(CustomerListQuery request, CancellationToken cancellationToken)
    {
        request.PageParameters.StoreId ??= identityService.GetStoreId();
        var result = await unitOfWork.CustomerRepository.GetAllAsync(request.PageParameters);
        return OperationResult<PaginatedResponse<CustomerResponse>>.SuccessResult(result);
    }
}
