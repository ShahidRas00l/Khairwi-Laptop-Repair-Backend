using Advertisement.Domain.Common;
using Advertisement.Domain.Enums;

namespace Advertisement.Domain.Entities;

public class QuickFixRequest : BaseEntity<int>
{
    public string Number { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = default!;
    public RepairDeviceType DeviceType { get; set; } = RepairDeviceType.Laptop;
    public string DeviceName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public DateTime? PreferredDate { get; set; }
    public QuickFixStatus Status { get; set; } = QuickFixStatus.Pending;
    public int? AssignedTechnicianUserId { get; set; }
    public User.User? AssignedTechnicianUser { get; set; }
    public DateTime? AssignedTime { get; set; }
    public DateTime? CompletedTime { get; set; }
    public string? ResolutionNotes { get; set; }

    public void Assign(int technicianUserId)
    {
        AssignedTechnicianUserId = technicianUserId;
        AssignedTime = DateTime.UtcNow;
        if (Status == QuickFixStatus.Pending || Status == QuickFixStatus.Cancelled)
            Status = QuickFixStatus.Assigned;
    }

    public void ChangeStatus(QuickFixStatus status)
    {
        Status = status;
        if (status == QuickFixStatus.Completed)
            CompletedTime = DateTime.UtcNow;
    }
}
