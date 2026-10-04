using Advertisement.Application.Common;

namespace Advertisement.Application.Features.CustomerDevices.Dtos;

public record CustomerDeviceStatusLogPageParameters : PageParameters
{
    public int? CustomerDeviceId { get; set; }
    public int? StoreId { get; set; }
}
