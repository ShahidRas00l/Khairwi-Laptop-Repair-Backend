using Advertisement.Domain.Common;
using Advertisement.Domain.Enums;

namespace Advertisement.Domain.Entities;

public class BookRepair : BaseEntity<int>
{
    public string Number { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Contact { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Imei { get; set; }
    public string DescriptionOfFault { get; set; } = string.Empty;
    public string DeviceName { get; set; } = string.Empty;
    public decimal AgreedAmount { get; set; }
    public decimal DepositAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public BookRepairStatus Status { get; set; } = BookRepairStatus.Pending;
    public int? CustomerId { get; set; }
    public Store Store { get; set; } = default!;

    public void Update(
        string name,
        string contact,
        string make,
        string model,
        string? imei,
        string descriptionOfFault,
        string deviceName,
        decimal agreedAmount,
        decimal depositAmount,
        decimal remainingAmount,
        BookRepairStatus status)
    {
        Name = name;
        Contact = contact;
        Make = make;
        Model = model;
        Imei = imei;
        DescriptionOfFault = descriptionOfFault;
        DeviceName = deviceName;
        AgreedAmount = agreedAmount;
        DepositAmount = depositAmount;
        RemainingAmount = remainingAmount;
        Status = status;
    }

    public void UpdateStatus(BookRepairStatus status)
    {
        Status = status;
    }
}
