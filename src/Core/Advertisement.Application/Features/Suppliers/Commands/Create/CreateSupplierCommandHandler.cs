using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.Suppliers.Commands.Create;

internal class CreateSupplierCommandHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<CreateSupplierCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = mapper.Map<Supplier>(request);

        // Auto-generate SortNumber if not provided
        if (request.SortNumber.HasValue && request.SortNumber.Value > 0)
        {
            supplier.SortNumber = request.SortNumber.Value;
        }
        else
        {
            // Get the highest sort number and increment by 1
            var maxSortNumber = await unitOfWork.SupplierRepository.GetMaxSortNumberAsync();
            supplier.SortNumber = maxSortNumber + 1;
        }

        await unitOfWork.SupplierRepository.AddAsync(supplier);

        return OperationResult<bool>.SuccessResult(true);
    }
}
