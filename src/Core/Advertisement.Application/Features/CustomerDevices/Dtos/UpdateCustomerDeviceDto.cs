using Advertisement.Domain.Enums;

namespace Advertisement.Application.Features.CustomerDevices.Dtos;

public record UpdateCustomerDeviceDto(
    int Id,
    string Name,
    string Model,
    string? Imei,
    RepairPriority Priority,
    DeviceRepairStatus Status,
    string IssueDescription,
    DateTime? EstimatedCompletionDate,
    decimal LabCost,
    decimal QuotedPrice,
    decimal? Discount,
    RepairDeviceType DeviceType,
    int CustomerId
);
