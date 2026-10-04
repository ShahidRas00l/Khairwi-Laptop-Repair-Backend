using Advertisement.Domain.Enums;

namespace Advertisement.Application.Features.CustomerDevices.Dtos;

public record CustomerDeviceStatusLogResponse
{
    public int Id { get; set; }
    public int CustomerDeviceId { get; set; }
    public DeviceRepairStatus OldStatus { get; set; }
    public string OldStatusText { get; set; } = string.Empty;
    public DeviceRepairStatus NewStatus { get; set; }
    public string NewStatusText { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public int ChangedBy { get; set; }
    public int StoreId { get; set; }
    public DateTime CreatedTime { get; set; }
}
