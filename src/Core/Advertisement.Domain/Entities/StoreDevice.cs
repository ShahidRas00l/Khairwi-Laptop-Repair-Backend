using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public class StoreDevice : BaseEntity<int>
{
    public string DeviceIdentifier { get; set; } = string.Empty;
    public string DeviceName { get; set; } = string.Empty;
    public string? FriendlyName { get; set; }
    public string? TerminalId { get; set; }
    public bool IsAssigned { get; set; }
    public Store? Store { get; set; }
}