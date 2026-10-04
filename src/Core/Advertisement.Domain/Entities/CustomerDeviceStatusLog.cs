using Advertisement.Domain.Common;
using Advertisement.Domain.Enums;

namespace Advertisement.Domain.Entities;

public class CustomerDeviceStatusLog : BaseEntity<int>
{
    public int CustomerDeviceId { get; set; }
    public CustomerDevice CustomerDevice { get; set; } = default!;

    public DeviceRepairStatus OldStatus { get; set; }
    public DeviceRepairStatus NewStatus { get; set; }
    public string Notes { get; set; } = string.Empty;

    public int ChangedBy { get; set; } // UserId
     
    // Factory method for creating a status log
    public static CustomerDeviceStatusLog Create(
        int customerDeviceId,
        DeviceRepairStatus oldStatus,
        DeviceRepairStatus newStatus,
        string notes,
        int changedBy,
        int storeId)
    {
        return new CustomerDeviceStatusLog
        {
            CustomerDeviceId = customerDeviceId,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            Notes = notes,
            ChangedBy = changedBy,
            StoreId = storeId
        };
    }
}
