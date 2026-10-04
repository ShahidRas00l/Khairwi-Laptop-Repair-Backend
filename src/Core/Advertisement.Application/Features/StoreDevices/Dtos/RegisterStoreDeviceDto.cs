namespace Advertisement.Application.Features.StoreDevices.Dtos;

public record RegisterStoreDeviceDto(
    string DeviceIdentifier,
    string DeviceName,
    string? FriendlyName = null,
    string? TerminalId = null
);