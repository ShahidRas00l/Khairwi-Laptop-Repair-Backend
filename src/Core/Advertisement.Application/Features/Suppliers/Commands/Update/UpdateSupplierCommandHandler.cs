using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Suppliers.Commands.Update;

internal class UpdateSupplierCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateSupplierCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await unitOfWork.SupplierRepository.GetByIdAsync(request.Id);
        if (supplier == null)
            return OperationResult<bool>.NotFoundResult("Supplier not found.");

        // Update properties
        supplier.Name = request.Name;
        supplier.Notes = request.Notes;
        supplier.ContactPersonName = request.ContactPersonName;
        supplier.ContactPersonEmail = request.ContactPersonEmail;
        supplier.ContactPersonMobile = request.ContactPersonMobile;
        supplier.Status = request.Status;

        await unitOfWork.SupplierRepository.UpdateAsync(supplier);

        return OperationResult<bool>.SuccessResult(true);
    }
}