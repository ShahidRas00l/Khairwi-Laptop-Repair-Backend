using Advertisement.Domain.Enums;

namespace Advertisement.Application.Features.CustomerDevices.Dtos;

public record CustomerDeviceResponse
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Imei { get; set; }
    public RepairPriority Priority { get; set; }
    public string PriorityText { get; set; } = string.Empty;
    public DeviceRepairStatus Status { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public string IssueDescription { get; set; } = string.Empty;
    public DateTime? EstimatedCompletionDate { get; set; }
    public decimal LabCost { get; set; }
    public decimal QuotedPrice { get; set; }
    public decimal? Discount { get; set; }
    public RepairDeviceType DeviceType { get; set; }
    public string DeviceTypeText { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public int StoreId { get; set; }
    public DateTime CreatedTime { get; set; }
}
