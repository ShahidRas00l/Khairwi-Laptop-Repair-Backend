using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Suppliers.Dtos;
using Advertisement.Application.Models.Common;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.Suppliers.Queries.GetById;

public class GetSupplierByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<GetSupplierByIdQuery, OperationResult<SupplierResponse>>
{
    public async ValueTask<OperationResult<SupplierResponse>> Handle(GetSupplierByIdQuery request, CancellationToken cancellationToken)
    {
        var client = await unitOfWork.SupplierRepository.GetByIdAsync(request.Id);
        if (client is null)
            return OperationResult<SupplierResponse>.NotFoundResult("Supplier not found.");

        var response = mapper.Map<SupplierResponse>(client);
        return OperationResult<SupplierResponse>.SuccessResult(response);
    }
}