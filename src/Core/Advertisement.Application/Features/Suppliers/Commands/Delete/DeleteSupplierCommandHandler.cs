using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Suppliers.Commands.Delete;

public class DeleteSupplierCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService)
    : IRequestHandler<DeleteSupplierCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await unitOfWork.SupplierRepository.GetByIdAsync(request.ClientId);
        if (supplier == null)
            return OperationResult<bool>.NotFoundResult("Supplier not found.");

        supplier.DeletedBy = identityService.GetUserId();
        supplier.DeletedTime = DateTime.UtcNow;

        await unitOfWork.SupplierRepository.UpdateAsync(supplier);

        return OperationResult<bool>.SuccessResult(true);
    }
}