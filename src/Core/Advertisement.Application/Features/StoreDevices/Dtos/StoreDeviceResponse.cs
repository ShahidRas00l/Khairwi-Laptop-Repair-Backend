namespace Advertisement.Application.Features.StoreDevices.Dtos;

public record StoreDeviceResponse
{
    public int Id { get; set; }
    public int? StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string DeviceIdentifier { get; set; } = string.Empty;
    public string DeviceName { get; set; } = string.Empty;
    public string? FriendlyName { get; set; }
    public string? TerminalId { get; set; }
    public bool IsAssigned { get; set; }
    public DateTime CreatedTime { get; set; }
}