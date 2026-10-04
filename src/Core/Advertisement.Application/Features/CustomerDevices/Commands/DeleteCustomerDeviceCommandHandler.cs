using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CustomerDevices.Commands;

public class DeleteCustomerDeviceCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteCustomerDeviceCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteCustomerDeviceCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.CustomerDeviceRepository.GetByIdAsync(request.Id);
        if (entity == null)
            return OperationResult<bool>.FailureResult("Customer device not found");
        
        await unitOfWork.CustomerDeviceRepository.DeleteAsync(entity);
        return OperationResult<bool>.SuccessResult(true);
    }
}
