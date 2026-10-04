using Advertisement.Domain.Common;
using Advertisement.Domain.Enums;

namespace Advertisement.Domain.Entities;

public class CustomerDevice : BaseEntity<int>
{
    public string Number { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Imei { get; set; }
    public RepairPriority Priority { get; set; }
    public DeviceRepairStatus Status { get; set; }
    public string IssueDescription { get; set; } = string.Empty;
    public DateTime? EstimatedCompletionDate { get; set; }
    public decimal LabCost { get; set; }
    public decimal QuotedPrice { get; set; }
    public decimal? Discount { get; set; }
    public RepairDeviceType DeviceType { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = default!;
    public Store Store { get; set; } = default!;

    // Factory method for creating a new customer device
    public static CustomerDevice Create(
        string number,
        string name,
        string model,
        string? imei,
        RepairPriority priority,
        DeviceRepairStatus status,
        string issueDescription,
        DateTime? estimatedCompletionDate,
        decimal labCost,
        decimal quotedPrice,
        decimal? discount,
        RepairDeviceType deviceType,
        int customerId,
        int storeId)
    {
        return new CustomerDevice
        {
            Number = number,
            Name = name,
            Model = model,
            Imei = imei,
            Priority = priority,
            Status = status,
            IssueDescription = issueDescription,
            EstimatedCompletionDate = estimatedCompletionDate,
            LabCost = labCost,
            QuotedPrice = quotedPrice,
            Discount = discount,
            DeviceType = deviceType,
            CustomerId = customerId,
            StoreId = storeId
        };
    }

    // Domain method for updating customer device details
    public void Update(
        string name,
        string model,
        string? imei,
        RepairPriority priority,
        DeviceRepairStatus status,
        string issueDescription,
        DateTime? estimatedCompletionDate,
        decimal labCost,
        decimal quotedPrice,
        decimal? discount,
        RepairDeviceType deviceType,
        int customerId)
    {
        Name = name;
        Model = model;
        Imei = imei;
        Priority = priority;
        Status = status;
        IssueDescription = issueDescription;
        EstimatedCompletionDate = estimatedCompletionDate;
        LabCost = labCost;
        QuotedPrice = quotedPrice;
        Discount = discount;
        DeviceType = deviceType;
        CustomerId = customerId;
    }

    // Domain method for updating status
    public void UpdateStatus(DeviceRepairStatus status)
    {
        Status = status;
    }

    // Domain method for updating estimated completion date
    public void UpdateEstimatedCompletionDate(DateTime? estimatedCompletionDate)
    {
        EstimatedCompletionDate = estimatedCompletionDate;
    }
}
