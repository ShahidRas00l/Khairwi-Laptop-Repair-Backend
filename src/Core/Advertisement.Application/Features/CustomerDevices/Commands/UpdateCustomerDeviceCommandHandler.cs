using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.CustomerDevices.Extensions;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CustomerDevices.Commands;

public class UpdateCustomerDeviceCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateCustomerDeviceCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateCustomerDeviceCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.CustomerDeviceRepository.GetByIdAsync(request.Dto.Id);
        if (entity == null)
            return OperationResult<bool>.FailureResult("Customer device not found");

        // Verify customer exists if changed
        if (entity.CustomerId != request.Dto.CustomerId)
        {
            var customer = await unitOfWork.CustomerRepository.GetByIdAsync(request.Dto.CustomerId);
            if (customer == null)
                return OperationResult<bool>.FailureResult("Customer not found");
        }

        entity.UpdateFromDto(request.Dto);

        await unitOfWork.CustomerDeviceRepository.UpdateAsync(entity);

        return OperationResult<bool>.SuccessResult(true);
    }
}
