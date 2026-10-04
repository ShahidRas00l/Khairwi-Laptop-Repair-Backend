using Advertisement.Domain.Enums;

namespace Advertisement.Application.Features.DeviceLogs.Dto;

public class DeviceLogResponse
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public string DeviceName { get; set; } = default!;
    public DeviceLogAction Action { get; set; }
    public string ActionName { get; set; } = default!;
    public int? ReferenceId { get; set; }
    public string? Notes { get; set; }
    public int StoreId { get; set; }
    public int LoggedBy { get; set; }
    public string LoggedByName { get; set; } = default!;
    public DateTime LoggedAt { get; set; }
    public DateTime? PurchaseDate { get; set; }
}