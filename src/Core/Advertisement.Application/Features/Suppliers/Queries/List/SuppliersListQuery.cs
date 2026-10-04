using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Suppliers.Dtos;
using Advertisement.Application.Models.ApiResult;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Suppliers.Queries.List;

public record SuppliersListQuery(SupplierPageParameters ClientsPageParameters) : IRequest<OperationResult<PaginatedResponse<SupplierResponse>>>
{
}

public class SuppliersListQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<SuppliersListQuery, OperationResult<PaginatedResponse<SupplierResponse>>>
{
    public async ValueTask<OperationResult<PaginatedResponse<SupplierResponse>>> Handle(SuppliersListQuery request, CancellationToken cancellationToken)
    {
        var suppliers = await unitOfWork.SupplierRepository.GetAllAsync(request.ClientsPageParameters);

        return OperationResult<PaginatedResponse<SupplierResponse>>.SuccessResult(suppliers);
    }
}
