namespace Advertisement.Application.Features.StoreDevices.Dtos;

public record AssignStoreDeviceDto(
    int Id,
    int StoreId,
    string? FriendlyName = null,
    string? TerminalId = null
);