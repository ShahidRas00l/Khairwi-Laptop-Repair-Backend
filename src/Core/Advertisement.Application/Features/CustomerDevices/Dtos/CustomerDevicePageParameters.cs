using Advertisement.Application.Common;
using Advertisement.Domain.Enums;

namespace Advertisement.Application.Features.CustomerDevices.Dtos;

public record CustomerDevicePageParameters : PageParameters
{
    public string? Search { get; set; }
    public int? StoreId { get; set; }
    public int? CustomerId { get; set; }
    public DeviceRepairStatus? Status { get; set; }
    public RepairPriority? Priority { get; set; }
    public RepairDeviceType? DeviceType { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public bool IncludeAll { get; set; } = false;
}
