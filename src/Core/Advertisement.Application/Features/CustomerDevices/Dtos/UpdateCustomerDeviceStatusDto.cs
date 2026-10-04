using Advertisement.Domain.Enums;

namespace Advertisement.Application.Features.CustomerDevices.Dtos;

public record UpdateCustomerDeviceStatusDto(
    int CustomerDeviceId,
    DeviceRepairStatus NewStatus,
    string Notes
);
