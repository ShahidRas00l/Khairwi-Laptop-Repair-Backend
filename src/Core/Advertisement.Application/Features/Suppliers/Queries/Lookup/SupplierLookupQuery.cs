using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Suppliers.Dtos;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Suppliers.Queries.Lookup;

public record SupplierLookupQuery : IRequest<OperationResult<List<SupplierLookupResponse>>>
{
}

public class SupplierLookupQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<SupplierLookupQuery, OperationResult<List<SupplierLookupResponse>>>
{
    public async ValueTask<OperationResult<List<SupplierLookupResponse>>> Handle(SupplierLookupQuery request, CancellationToken cancellationToken)
    {
        var suppliers = await unitOfWork.SupplierRepository.GetLookupAsync();

        return OperationResult<List<SupplierLookupResponse>>.SuccessResult(suppliers);
    }
}
