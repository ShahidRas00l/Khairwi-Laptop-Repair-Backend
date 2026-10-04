using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.CustomerDevices.Extensions;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.CustomerDevices.Commands;

public class UpdateCustomerDeviceStatusCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService) : IRequestHandler<UpdateCustomerDeviceStatusCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateCustomerDeviceStatusCommand request, CancellationToken cancellationToken)
    {
        // Get the customer device
        var device = await unitOfWork.CustomerDeviceRepository.GetByIdAsync(request.Dto.CustomerDeviceId);
        if (device == null)
            return OperationResult<bool>.FailureResult("Customer device not found");

        // Check if status is actually changing
        if (device.Status == request.Dto.NewStatus)
            return OperationResult<bool>.FailureResult("New status is the same as current status");

        var storeId = identityService.GetStoreId();
        var userId = identityService.GetUserId(); // Assuming there's a GetUserId method

        // Create status log entry
        var statusLog = device.CreateStatusLog(
            request.Dto.NewStatus,
            request.Dto.Notes,
            userId,
            storeId.Value
        );

        // Update the device status
        device.UpdateStatusFromDto(request.Dto);

        // Add status log to repository
        await unitOfWork.CustomerDeviceStatusLogRepository.AddAsync(statusLog);

        // Update the device
        await unitOfWork.CustomerDeviceRepository.UpdateAsync(device);

        return OperationResult<bool>.SuccessResult(true);
    }
}
