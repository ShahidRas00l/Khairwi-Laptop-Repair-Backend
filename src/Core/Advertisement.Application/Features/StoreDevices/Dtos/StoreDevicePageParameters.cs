using Advertisement.Application.Common;

namespace Advertisement.Application.Features.StoreDevices.Dtos;

public record StoreDevicePageParameters : PageParameters
{
    public string? Search { get; set; }
    public int? StoreId { get; set; }
    public bool? IsAssigned { get; set; }
    public bool IncludeAll { get; set; }
}