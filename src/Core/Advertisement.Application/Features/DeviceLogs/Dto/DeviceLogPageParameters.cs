using Advertisement.Application.Common;

namespace Advertisement.Application.Features.DeviceLogs.Dto;

public record DeviceLogPageParameters : PageParameters
{
    public int? DeviceId { get; set; }
    public int? StoreId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string? Action { get; set; } = default!;
    public string? Search { get; set; } = default!;
}