using Advertisement.Application.Common;
using Advertisement.Domain.Enums;

namespace Advertisement.Application.Features.QuickFixes.Dtos;

public record CreateQuickFixDto(
    RepairDeviceType DeviceType,
    string DeviceName,
    string Description,
    string Address,
    string ContactNumber,
    DateTime? PreferredDate);

public record QuickFixResponse
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerPhone { get; set; }
    public RepairDeviceType DeviceType { get; set; }
    public string DeviceName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public DateTime? PreferredDate { get; set; }
    public QuickFixStatus Status { get; set; }
    public int? AssignedTechnicianUserId { get; set; }
    public string? AssignedTechnicianName { get; set; }
    public DateTime? AssignedTime { get; set; }
    public DateTime? CompletedTime { get; set; }
    public string? ResolutionNotes { get; set; }
    public DateTime CreatedTime { get; set; }
}

public record QuickFixPageParameters : PageParameters
{
    public int? StoreId { get; set; }
    public int? CustomerId { get; set; }
    public QuickFixStatus? Status { get; set; }
    public string? Search { get; set; }
}
