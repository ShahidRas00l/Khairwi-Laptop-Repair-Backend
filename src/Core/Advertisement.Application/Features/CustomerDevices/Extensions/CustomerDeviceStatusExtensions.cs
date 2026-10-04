using Advertisement.Application.Features.CustomerDevices.Dtos;
using Advertisement.Domain.Entities;
using Advertisement.Domain.Enums;

namespace Advertisement.Application.Features.CustomerDevices.Extensions;

public static class CustomerDeviceStatusExtensions
{
    public static CustomerDeviceStatusLog CreateStatusLog(
        this CustomerDevice device,
        DeviceRepairStatus newStatus,
        string notes,
        int changedBy,
        int storeId)
    {
        return CustomerDeviceStatusLog.Create(
            device.Id,
            device.Status,
            newStatus,
            notes,
            changedBy,
            storeId
        );
    }

    public static void UpdateStatusFromDto(this CustomerDevice device, UpdateCustomerDeviceStatusDto dto)
    {
        device.UpdateStatus(dto.NewStatus);
    }
}
